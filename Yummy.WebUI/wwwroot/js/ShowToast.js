function showToast(message) {
    const toast = document.getElementById("custom-toast");
    const toastIcon = document.getElementById("toast-icon");
    const toastMsg = document.getElementById("toast-message");

    toastMsg.innerText = message;

    // Mesaja göre renk değişimi
    if (message.includes("onaylandı")) {
        toast.style.background = "#2ecc71";  // yeşil
        toastIcon.style.background = "#27ae60";
    }
    else if (message.includes("beklemeye")) {
        toast.style.background = "#f39c12";  // turuncu
        toastIcon.style.background = "#d68910";
    }
    else if (message.includes("iptal")) {
        toast.style.background = "#e74c3c";  // kırmızı
        toastIcon.style.background = "#c0392b";
    }

    toast.classList.add("toast-show");

    setTimeout(() => {
        toast.classList.remove("toast-show");
    }, 2000);
}
