<a id="source-5765622e436c69656e742f777777726f6f742f696e6465782e68746d6c"></a>

### File: Web.Client/wwwroot/index.html

Lines: 1-47

```html
<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Web.Client</title>
    <script>
        (function (l) {
            if (l.search[1] === '/') {
                var decoded = l.search.slice(1).split('&').map(function (s) {
                    return s.replaceAll('~and~', '&')
                }).join('?');
                window.history.replaceState(null, null,
                    l.pathname.slice(0, -1) + decoded + l.hash
                );
            }
        }(window.location))
    </script>
    <base href="./" />
    <link rel="preload" id="webassembly" />
    <link rel="stylesheet" href="css/app.css" />
    <link href="Web.Client.styles.css" rel="stylesheet" />
    <link href="_content/beauo/css/load.css" rel="stylesheet" />
    <link href="manifest.webmanifest" rel="manifest" />
    <link rel="apple-touch-icon" sizes="512x512" href="icon-512.png" />
    <link rel="apple-touch-icon" sizes="192x192" href="icon-192.png" />
    <script type="importmap"></script>
</head>

<body>
    <div id="app">
        <svg class="loading-progress">
            <circle r="40%" cx="50%" cy="50%" />
            <circle r="40%" cx="50%" cy="50%" />
        </svg>
        <div class="loading-progress-text"></div>
    </div>

    <div id="blazor-error-ui">
        An unhandled error has occurred.
        <a href="." class="reload">Reload</a>
        <span class="dismiss">🗙</span>
    </div>
    <script src="_framework/blazor.webassembly#[.{fingerprint}].js"></script>
</body>
</html>
```

<a id="source-626561756f2e73746f726965732f777777726f6f742f696672616d652e68746d6c"></a>

### File: beauo.stories/wwwroot/iframe.html

Lines: 1-38

```html
<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>beauo.stories</title>
    <base href="/" />
    <link rel="preload" id="webassembly" />
    <!--
    If you need to add <link> or <script> elements to include CSS
    or JavaScript files for canvas views of your Stories,
    YOU SHOULD PLACE THEM HERE, not in the "index.html" file.
    -->
    <link href="_content/beauo/css/load.css" rel="stylesheet" />
    <link rel="stylesheet" href="css/blazor-ui.css" />
    <link rel="stylesheet" href="beauo.stories.styles.css" />
    <script type="importmap"></script>
</head>

<body>
    <div id="app">
    </div>

    <div id="blazor-error-ui">
        An unhandled error has occurred.
        <a href="" class="reload">Reload</a>
        <a class="dismiss">🗙</a>
    </div>

    <!--
    If you need to add <script> elements to include
    JavaScript files for canvas views of your Stories,
    YOU SHOULD PLACE THEM HERE, not in the "index.html" file.
    -->
    <script src="_framework/blazor.webassembly#[.{fingerprint}].js"></script>
</body>
</html>
```

<a id="source-626561756f2e73746f726965732f777777726f6f742f696e6465782e68746d6c"></a>

### File: beauo.stories/wwwroot/index.html

Lines: 1-43

```html
<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>beauo.stories</title>
    <base href="/" />
    <link rel="preload" id="webassembly" />
    <!--
    DON'T PUT ANY ADDITIONAL CSS OR JAVASCRIPT LINKS IN THIS FILE.
    Please do that in the "iframe.html" instead.
    -->
    <link rel="stylesheet" href="css/blazor-ui.css" />
    <script type="importmap"></script>
</head>

<body>
    <div id="app">
        <div class="loading-progress">
            <svg>
                <circle r="40%" cx="50%" cy="50%" />
                <circle r="40%" cx="50%" cy="50%" />
            </svg>
            <div class="text"></div>
            <img src="_content/BlazingStory/images/icon.min.svg" />
        </div>
    </div>

    <div id="blazor-error-ui">
        An unhandled error has occurred.
        <a href="" class="reload">Reload</a>
        <a class="dismiss">🗙</a>
    </div>

    <!--
    DON'T PUT ANY ADDITIONAL JAVASCRIPT LINKS IN THIS FILE.
    Please do that in the "iframe.html" instead.
    -->
    <script src="_framework/blazor.webassembly#[.{fingerprint}].js"></script>
</body>

</html>
```

