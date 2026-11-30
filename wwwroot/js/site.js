const form = document.getElementById('op');
if (form) {
  const status = document.getElementById('status');
  const fileInput = document.getElementById('file');
  const sample = document.getElementById('sample');
  fileInput.addEventListener('change', () => { if (fileInput.files.length) sample.checked = false; });

  form.addEventListener('submit', async (e) => {
    e.preventDefault();
    const data = new FormData(form);
    // Unchecked checkboxes are not posted, so send explicit false values.
    for (const n of ['ApplyWatermark', 'ApplyPassword'])
      if (form.elements[n] && !form.elements[n].checked) data.set(n, 'false');
    data.set('UseSample', sample.checked || !fileInput.files.length ? 'true' : 'false');
    status.className = 'muted';
    status.textContent = 'Working…';
    try {
      // The base href in the layout makes this relative URL resolve under /document-protection-and-watermark/.
      const res = await fetch('api/' + form.dataset.id, { method: 'POST', body: data });
      if (!res.ok) {
        const json = await res.json().catch(() => ({}));
        throw new Error(json.error || 'The operation failed.');
      }
      const blob = await res.blob();
      const a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = res.headers.get('X-File-Name') || 'output';
      document.body.append(a);
      a.click();
      a.remove();
      URL.revokeObjectURL(a.href);
      status.textContent = '';
    } catch (err) {
      status.className = 'err';
      status.textContent = err.message;
    }
  });
}
