const pass = document.getElementById('Password');
            document.getElementById('togglePass').addEventListener('click', function () {
                const show = pass.type === 'password';
                pass.type = show ? 'text' : 'password';
                this.querySelector('i').className = show ? 'bi bi-eye-slash' : 'bi bi-eye';
            });