window.edorFeedback = {
  send: async function () {
    return {
      success: false,
      message: 'Formularz opinii jest tymczasowo wyłączony.'
    };
  },

  copy: async function (text) {
    await navigator.clipboard.writeText(text);
  }
};