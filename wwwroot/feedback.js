window.edorFeedback = {
  send: async function (kind, rating, email, message, fullName, department, officeCode) {
    try {
      const fields = new FormData();
      fields.append('rodzaj', kind);
      fields.append('ocena', rating);
      fields.append('email', email);
      fields.append('message', message);
      fields.append('imie_nazwisko', fullName);
      fields.append('dzial', department);
      fields.append('kod_urzedu', officeCode);
      fields.append('_subject', 'eDorRaport - nowe zgloszenie');
      const response = await fetch('https://formspree.io/f/xdezjaaq', {
        method: 'POST', body: fields, headers: { 'Accept': 'application/json' }
      });
      if (response.ok) return { success: true, message: '' };
      return { success: false, message: 'Serwer zwrócił HTTP ' + response.status + '.' };
    } catch (error) {
      return { success: false, message: 'Brak połączenia lub blokada żądania.' };
    }
  },
  copy: async function(text) { await navigator.clipboard.writeText(text); }
};
