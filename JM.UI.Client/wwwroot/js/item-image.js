// Item image picker helper.
//
// Why this lives in JS instead of using Blazor's InputFile:
// this app is Blazor Server, so every byte an InputFile reads travels over the
// SignalR circuit. A phone photo is easily 4-5 MB, and the Items page stores it
// on every size of a color. Picking the file in the browser lets us downscale it
// to ~1200px / JPEG 80 first, so only ~150-250 KB crosses the wire.
//
// The picker itself is a native <label> wrapping a hidden <input type="file">
// with a data-key attribute. The browser opens the file dialog on its own, so
// there is no "click() lost the user activation" problem that a Blazor
// round-trip can cause. One delegated change listener handles every input.
//
// Usage from .NET:
//   await js.InvokeVoidAsync("afisItemImage.bind", dotNetRef);
// and the component exposes [JSInvokable] OnImagePicked(string key, string dataUrl)
// and [JSInvokable] OnImageError(string message).
window.afisItemImage = (function () {
    var dotNetRef = null;
    var listenerInstalled = false;
    var allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];
    var maxFileBytes = 5 * 1024 * 1024;       // what the user may pick
    var maxPayloadChars = 1024 * 1024;        // what may cross the circuit
    var maxDimension = 1200;
    var jpegQuality = 0.8;

    function bind(ref) {
        dotNetRef = ref;
        if (listenerInstalled) return;
        listenerInstalled = true;
        document.addEventListener('change', onDocumentChange);
    }

    function unbind() {
        dotNetRef = null;
        if (!listenerInstalled) return;
        document.removeEventListener('change', onDocumentChange);
        listenerInstalled = false;
    }

    function onDocumentChange(ev) {
        var input = ev.target;
        if (!input || !input.classList || !input.classList.contains('afis-img-file')) return;

        var key = input.getAttribute('data-key');
        var file = input.files && input.files[0] ? input.files[0] : null;
        // Reset so picking the same file again still fires a change event.
        input.value = '';
        if (!file || !dotNetRef) return;

        var type = (file.type || '').toLowerCase();
        if (allowedTypes.indexOf(type) < 0) {
            notifyError('Only JPG, JPEG, PNG and WEBP images are allowed.');
            return;
        }
        if (file.size > maxFileBytes) {
            notifyError('Image is larger than 5 MB. Please choose a smaller file.');
            return;
        }

        var reader = new FileReader();
        reader.onload = function () {
            var original = reader.result;
            downscale(original).then(function (resized) {
                // Never make a small image bigger by re-encoding it.
                var payload = (resized && resized.length < original.length) ? resized : original;
                if (payload.length > maxPayloadChars) {
                    notifyError('Image is still too large after resizing. Please choose a smaller image.');
                    return;
                }
                if (dotNetRef) dotNetRef.invokeMethodAsync('OnImagePicked', key, payload);
            });
        };
        reader.onerror = function () {
            notifyError('Could not read the selected image.');
        };
        reader.readAsDataURL(file);
    }

    function notifyError(message) {
        if (dotNetRef) dotNetRef.invokeMethodAsync('OnImageError', message);
    }

    function downscale(dataUrl) {
        return new Promise(function (resolve) {
            var img = new Image();
            img.onload = function () {
                try {
                    var w = img.naturalWidth;
                    var h = img.naturalHeight;
                    if (!w || !h) { resolve(null); return; }
                    var ratio = Math.min(1, maxDimension / Math.max(w, h));
                    w = Math.max(1, Math.round(w * ratio));
                    h = Math.max(1, Math.round(h * ratio));

                    var canvas = document.createElement('canvas');
                    canvas.width = w;
                    canvas.height = h;
                    var ctx = canvas.getContext('2d');
                    // JPEG has no alpha channel - paint white so PNG transparency
                    // does not turn black.
                    ctx.fillStyle = '#ffffff';
                    ctx.fillRect(0, 0, w, h);
                    ctx.drawImage(img, 0, 0, w, h);
                    resolve(canvas.toDataURL('image/jpeg', jpegQuality));
                } catch (e) {
                    resolve(null);
                }
            };
            img.onerror = function () { resolve(null); };
            img.src = dataUrl;
        });
    }

    return { bind: bind, unbind: unbind };
})();
