import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { mkdtemp, mkdir, readFile, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { test } from "node:test";

const targets = fileURLToPath(new URL("../../Directory.Build.targets", import.meta.url));

async function fixture(t, projectName = "beauo.style") {
    const root = await mkdtemp(path.join(tmpdir(), "beauo-sass-cleanup-"));
    t.after(() => rm(root, { recursive: true, force: true }));
    await mkdir(path.join(root, "Components"), { recursive: true });
    await mkdir(path.join(root, "Layout"), { recursive: true });
    await mkdir(path.join(root, "wwwroot", "css"), { recursive: true });
    await mkdir(path.join(root, "wwwroot", "vendor"), { recursive: true });
    const files = {
        "Components/Old.razor.css": "old",
        "Components/Old.razor.css.map": "old map",
        "Components/Live.razor.scss": ".live {}",
        "Components/Live.razor.css": "old live",
        "Components/Live.razor.css.map": "old live map",
        "Components/Handwritten.razor": "component",
        "Components/Handwritten.razor.css": "handwritten",
        "Components/UnmappedOld.razor.css": "orphan",
        "Components/Old.razor.min.css": "old minified",
        "Components/Kept.razor": "component",
        "Components/Kept.razor.min.css": "kept minified",
        "Components/SassOnly.razor.scss": ".kept {}",
        "Components/SassOnly.razor.css": "kept Sass output",
        "Components/SassOnly.razor.min.css": "kept Sass output",
        "Layout/Old.razor.css": "old layout",
        "wwwroot/css/old.css": "old global",
        "wwwroot/css/old.css.map": "old global map",
        "wwwroot/css/missing.css.map": "map without CSS",
        "wwwroot/css/old.min.css": "old mapped minified",
        "wwwroot/css/old.min.css.map": "old minified map",
        "wwwroot/css/unmapped.min.css": "old minified",
        "wwwroot/vendor/vendor.min.css": "vendor"
    };
    await Promise.all(Object.entries(files).map(([name, content]) => writeFile(path.join(root, name), content)));
    const project = path.join(root, `${projectName}.proj`);
    await writeFile(project, `<Project>
  <Import Project="${targets}" Condition="Exists('${targets}')" />
  <Target Name="Compile Sass">
    <WriteLinesToFile File="$(MSBuildProjectDirectory)/Components/Live.razor.css" Lines="regenerated" Overwrite="true" />
    <WriteLinesToFile File="$(MSBuildProjectDirectory)/Components/Live.razor.css.map" Lines="regenerated map" Overwrite="true" />
  </Target>
  <Target Name="Build" DependsOnTargets="Compile Sass" />
</Project>`);
    return { root, project };
}

async function exists(root, name) {
    try { await readFile(path.join(root, name)); return true; }
    catch (error) { if (error.code === "ENOENT") return false; throw error; }
}

function build(project, ...properties) {
    execFileSync("dotnet", ["msbuild", project, "-nologo", "-t:Build", ...properties], { encoding: "utf8" });
}

test("build clears generated stylesheet folders and regenerates current Sass", async t => {
    const { root, project } = await fixture(t);
    build(project);
    for (const name of ["Components/Old.razor.css", "Components/Old.razor.css.map", "Components/UnmappedOld.razor.css", "Components/Old.razor.min.css", "Components/Handwritten.razor.css", "Components/Kept.razor.min.css", "Components/SassOnly.razor.css", "Components/SassOnly.razor.min.css", "Layout/Old.razor.css", "wwwroot/css/old.css", "wwwroot/css/old.css.map", "wwwroot/css/missing.css.map", "wwwroot/css/old.min.css", "wwwroot/css/old.min.css.map", "wwwroot/css/unmapped.min.css"]) {
        assert.equal(await exists(root, name), false, `${name} should be removed`);
    }
    assert.equal((await readFile(path.join(root, "Components/Live.razor.css"), "utf8")).trim(), "regenerated");
    assert.equal((await readFile(path.join(root, "Components/Live.razor.css.map"), "utf8")).trim(), "regenerated map");
    assert.equal(await readFile(path.join(root, "wwwroot/vendor/vendor.min.css"), "utf8"), "vendor");
});

test("cleanup works for any project name", async t => {
    for (const projectName of ["Web.Client", "beauo", "New.Project"]) {
        const { root, project } = await fixture(t, projectName);
        build(project);
        assert.equal(await exists(root, "Components/Old.razor.min.css"), false);
        assert.equal(await exists(root, "Components/Old.razor.css.map"), false);
    }
});

test("design-time builds and disabled Sass compilation do not delete outputs", async t => {
    for (const property of ["-p:DesignTimeBuild=true", "-p:SassCompilerEnableBuildTask=false"]) {
        const { root, project } = await fixture(t);
        build(project, property);
        assert.equal(await exists(root, "Components/Old.razor.css"), true);
        assert.equal(await exists(root, "Components/Old.razor.css.map"), true);
    }
});