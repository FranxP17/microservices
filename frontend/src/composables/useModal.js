import { ref } from "vue";

export function useModal() {
  const isModalOpen = ref(false);

  function openModal() {
    isModalOpen.value = true;
  }

  function setModalOpen(value) {
    isModalOpen.value = value;
  }

  return {
    isModalOpen,
    openModal,
    setModalOpen,
  };
}
