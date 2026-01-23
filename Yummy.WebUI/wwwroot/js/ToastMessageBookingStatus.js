$(function () {
    try {
        var toastEl = document.getElementById('toast-message');
        if (!toastEl) return;

        var raw = toastEl.dataset ? toastEl.dataset.msg : toastEl.getAttribute('data-msg') || "";
        var message = "";

        // raw: eğer TempData null ise "null" stringi gelir; eğer stringse JSON quoted string gelir: "\"metin\""
        if (raw && raw !== "null") {
            try {
                message = JSON.parse(raw); // güvenli: raw JSON'u JS string'ine çevirir
            } catch (e) {
                // parse başarısız olursa direk raw'ı kullan (koruyucu fallback)
                message = raw;
            }
        }

        if (message) {
            $("#toast-message").text(message).fadeIn(300);
            setTimeout(function () { $("#toast-message").fadeOut(400); }, 2000);
        }
    } catch (e) {
        console.error("Toast gösterme hatası:", e);
    }
});