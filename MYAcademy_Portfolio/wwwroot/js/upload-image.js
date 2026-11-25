const fileInput = document.getElementById('ImageFile');
    const fileInfo  = document.getElementById('fileInfo');
    const maxSize   = 5 * 1024 * 1024;

    fileInput.addEventListener('change', function () {
        const file = this.files[0];

        if (!file) {
            fileInfo.textContent = 'Henüz resim seçilmedi.';
            fileInfo.className = 'form-text';
            return;
        }

        const isImage = file.type.startsWith('image/');
        const sizeMb = (file.size / 1024 / 1024).toFixed(2);

        if (!isImage) {
            fileInfo.textContent = 'Sadece görsel dosyası seçebilirsiniz.';
            fileInfo.className = 'form-text text-danger';
            this.value = '';
        } else if (file.size > maxSize) {
            fileInfo.textContent = 'Dosya 5 MB sınırını aşıyor (' + sizeMb + ' MB).';
            fileInfo.className = 'form-text text-danger';
            this.value = '';
        } else {
            fileInfo.textContent = file.name + ' (' + sizeMb + ' MB)';
            fileInfo.className = 'form-text text-success';
        }
    });

            
   document.addEventListener('DOMContentLoaded', function () {
        const fileInput = document.getElementById('ImageFile');
        const preview = document.getElementById('imagePreview');
        const placeholder = document.getElementById('previewPlaceholder');
        const fileInfo = document.getElementById('fileInfo');

        fileInput.addEventListener('change', function () {
            const file = this.files[0];
            if (!file) {
                fileInfo.textContent = 'Henüz resim seçilmedi.';
                return;
            }

            fileInfo.textContent = file.name + ' (' + (file.size / 1024).toFixed(0) + ' KB)';
            preview.src = URL.createObjectURL(file);
            preview.classList.remove('d-none');
            placeholder.classList.add('d-none');
        });
    });
