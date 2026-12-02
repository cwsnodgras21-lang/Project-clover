mergeInto(LibraryManager.library, {
  CloverLockTouch: function () {
    var canvas = document.querySelector("#unity-canvas");
    if (!canvas) return;
    canvas.style.touchAction = "none";
    if (canvas.parentElement) canvas.parentElement.style.touchAction = "none";
    document.documentElement.style.touchAction = "none";
    document.body.style.touchAction = "none";
  }
});
