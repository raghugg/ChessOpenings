// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Copy buttons: <button data-copy-target="#element-id">
document.addEventListener("click", function (e) {
    var button = e.target.closest("[data-copy-target]");
    if (!button) {
        return;
    }

    var target = document.querySelector(button.dataset.copyTarget);
    if (!target || !navigator.clipboard) {
        return;
    }

    var label = button.textContent;
    navigator.clipboard.writeText(target.textContent.trim()).then(function () {
        button.textContent = "Copied!";
        setTimeout(function () { button.textContent = label; }, 1500);
    });
});
