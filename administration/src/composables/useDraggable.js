import { onMounted, onBeforeUnmount, ref } from "vue";

export function useDraggable(dialogRef, handleRef, options = {}) {
  const { disabled = () => false, margin = 8 } = options;

  const isDragging = ref(false);

  let startX = 0;
  let startY = 0;
  let initialLeft = 0;
  let initialTop = 0;
  let pointerId = null;

  function clamp(value, min, max) {
    return Math.min(Math.max(value, min), Math.max(min, max));
  }

  function setPosition(left, top) {
    const dialog = dialogRef.value;
    if (!dialog) return;

    const maxLeft = window.innerWidth - dialog.offsetWidth - margin;
    const maxTop = window.innerHeight - dialog.offsetHeight - margin;

    dialog.style.left = `${clamp(left, margin, maxLeft)}px`;
    dialog.style.top = `${clamp(top, margin, maxTop)}px`;
    dialog.style.transform = "none";
  }

  function handlePointerDown(event) {
    const dialog = dialogRef.value;
    const handle = handleRef.value;

    if (!dialog || !handle || disabled()) return;
    if (event.button !== 0) return;
    if (event.target.closest("button, input, textarea, select, a")) return;

    const rect = dialog.getBoundingClientRect();

    isDragging.value = true;
    pointerId = event.pointerId;

    startX = event.clientX;
    startY = event.clientY;

    initialLeft = rect.left;
    initialTop = rect.top;

    handle.setPointerCapture(pointerId);

    event.preventDefault();
  }

  function handlePointerMove(event) {
    if (!isDragging.value || event.pointerId !== pointerId) return;

    const deltaX = event.clientX - startX;
    const deltaY = event.clientY - startY;

    setPosition(initialLeft + deltaX, initialTop + deltaY);
  }

  function stopDragging(event) {
    if (!isDragging.value) return;
    if (event && event.pointerId !== pointerId) return;

    const handle = handleRef.value;

    if (handle?.hasPointerCapture(pointerId)) {
      handle.releasePointerCapture(pointerId);
    }

    isDragging.value = false;
    pointerId = null;
  }

  function handleResize() {
    const dialog = dialogRef.value;

    if (!dialog || isDragging.value) return;

    const rect = dialog.getBoundingClientRect();

    setPosition(rect.left, rect.top);
  }

  onMounted(() => {
    const handle = handleRef.value;

    if (!handle) return;

    handle.addEventListener("pointerdown", handlePointerDown);
    handle.addEventListener("pointermove", handlePointerMove);
    handle.addEventListener("pointerup", stopDragging);
    handle.addEventListener("pointercancel", stopDragging);

    window.addEventListener("resize", handleResize);
  });

  onBeforeUnmount(() => {
    const handle = handleRef.value;

    if (handle) {
      handle.removeEventListener("pointerdown", handlePointerDown);
      handle.removeEventListener("pointermove", handlePointerMove);
      handle.removeEventListener("pointerup", stopDragging);
      handle.removeEventListener("pointercancel", stopDragging);
    }

    window.removeEventListener("resize", handleResize);
  });

  return {
    isDragging,
  };
}
