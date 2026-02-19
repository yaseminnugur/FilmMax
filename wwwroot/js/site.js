// Film Sitesi Scripti
document.addEventListener("DOMContentLoaded", function () {
    console.log("🎬 Film Sitesi yüklendi!");

    // Örnek: Tüm butonlara tıklandığında animasyon ver
    const buttons = document.querySelectorAll("button");
    buttons.forEach(btn => {
        btn.addEventListener("click", () => {
            btn.classList.add("btn-clicked");
            setTimeout(() => btn.classList.remove("btn-clicked"), 300);
        });
    });
});
