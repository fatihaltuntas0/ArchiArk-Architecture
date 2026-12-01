# ArchiArk canlıya alma: elle yapılacaklar

Kaynak: `docs/superpowers/plans/2026-12-01-production-deploy.md` (Ek A). Sunucu: Contabo VPS, alan adı `archiark.fatihaltuntas.com`.

> Komutlarda `<...>` yer tutucudur. "PC" = senin Windows bilgisayarın (Git Bash veya PowerShell), "SUNUCU" = `ssh fatih@77.216.148.203` ile bağlandığın Contabo makinesi.

### A) GHCR okuma token'ı ve `docker login` (bir kez)
1. GitHub → sağ üst profil → **Settings** → **Developer settings** → **Personal access tokens** → **Tokens (classic)** → **Generate new token (classic)**.
2. Note: `archiark-server-pull`. Expiration: 90 gün (süre dolunca yenilemen gerekir) ya da "No expiration". **Sadece `read:packages` kutusunu işaretle.** Oluştur ve token'ı kopyala (bir daha gösterilmez).
3. SUNUCU'da (token geçmişe yazılmasın diye böyle gir):
   ```bash
   read -rs GHCR_TOKEN; echo "$GHCR_TOKEN" | docker login ghcr.io -u fatihaltuntas0 --password-stdin; unset GHCR_TOKEN
   ```
   Beklenen: `Login Succeeded`.

### B) Kısıtlı deploy anahtarı (Görev 8'de)
1. PC'de (**Git Bash**; PowerShell 5.1 `-N ""` ve `~` konusunda sorun çıkarır): `ssh-keygen -t ed25519 -f ~/.ssh/archiark_deploy -C "github-actions-archiark" -N ""` (iki dosya çıkar: `archiark_deploy` özel, `archiark_deploy.pub` genel anahtar).
2. SUNUCU'da `nano ~/.ssh/authorized_keys` ve dosyanın **sonuna tek satır** ekle (genel anahtarın içeriğini `.pub` dosyasından yapıştır):
   ```
   command="/home/fatih/apps/archiark/deploy.sh",restrict ssh-ed25519 AAAA...tamami... github-actions-archiark
   ```
   Bu anahtarla bağlanan herkes yalnızca `deploy.sh` çalıştırabilir; kabuk, port yönlendirme, dosya kopyalama yok.
3. PC'de test: `ssh -i ~/.ssh/archiark_deploy fatih@77.216.148.203` → `deploy.sh` çalışır (pull + up) ve bağlantı kapanır. `ssh -i ~/.ssh/archiark_deploy fatih@77.216.148.203 ls` de `ls` değil yine `deploy.sh` çalıştırır.
4. Sunucu parmak izini sabitlemek için PC'de: `ssh-keyscan -t ed25519 77.216.148.203 | tee ~/archiark_hostkey.txt | ssh-keygen -lf -` (parmak izini yazar). Bunu SUNUCU'daki `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub` çıktısıyla karşılaştır; aynıysa `~/archiark_hostkey.txt` içeriği `DEPLOY_KNOWN_HOSTS` olacak.
5. GitHub → depo → **Settings** → **Secrets and variables** → **Actions** → **New repository secret** ile dört secret:
   - `DEPLOY_HOST` = `77.216.148.203`
   - `DEPLOY_USER` = `fatih`
   - `DEPLOY_SSH_KEY` = `~/.ssh/archiark_deploy` dosyasının **tüm** içeriği (`-----BEGIN` ... `END-----` dahil)
   - `DEPLOY_KNOWN_HOSTS` = `~/archiark_hostkey.txt` dosyasındaki satır
   (Git Bash'te GitHub CLI ile: `gh secret set DEPLOY_SSH_KEY < ~/.ssh/archiark_deploy`).

### C) Dosyaları kopyala ve `.env` doldur (Görev 6)
1. PC'de depo kökünden:
   ```bash
   ssh fatih@77.216.148.203 "mkdir -p ~/apps/archiark"
   scp deploy/docker-compose.yml deploy/deploy.sh deploy/backup.sh deploy/.env.example fatih@77.216.148.203:~/apps/archiark/
   ```
2. SUNUCU'da:
   ```bash
   cd ~/apps/archiark && chmod +x deploy.sh backup.sh && cp .env.example .env && chmod 600 .env && nano .env
   ```
3. Değerler:
   - `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_EXPIRE_MINUTES`, `AWS_*`: PC'de `dotnet user-secrets list --project ArchiArk.API` çıktısındaki değerlerle aynı (AWS anahtarları aynı bucket'ı kullanır).
   - `JWT_KEY`: **yeni** bir anahtar üret: SUNUCU'da `openssl rand -base64 48` (en az 32 karakter; canlıda geliştirme anahtarını kullanma).
   - `DB_PASSWORD`: `echo "$(openssl rand -hex 24)Q"` çıktısı. Hex değer `;` ve `=` içermez (bağlantı dizesini bozmaz); sondaki `Q` büyük harf ekler, çünkü SQL Server parola kuralı dört karakter sınıfından en az üçünü ister. Aynı parola D-6'da kullanılır.
   - `IMAGE_TAG` satırını boş bırak ya da `latest` yap.

### D) Veriyi taşı (Görev 6)
1. PC'de yerel veritabanı adını bul: `dotnet user-secrets list --project ArchiArk.API` içindeki `ConnectionStrings:SqlConnection` değerinde `Database=` / `Initial Catalog=`. Yedek al (SSMS: veritabanına sağ tık → **Tasks → Back Up…** → *Copy-only backup* işaretli; **sıkıştırmayı açma**, yerel sunucun Express/LocalDB olabilir ve onlar sıkıştırılmış yedek alamaz; hedef `C:\temp\ArchiArk.bak`). T-SQL ile: `BACKUP DATABASE [<db>] TO DISK = N'C:\temp\ArchiArk.bak' WITH COPY_ONLY, CHECKSUM;` (SQL Server hizmetinin o klasöre yazma izni olmalı).
2. PC'de (**Git Bash**; yol `/c/temp/...` biçiminde, ters eğik çizgiler Git Bash'te kaybolur):
   ```bash
   ssh fatih@77.216.148.203 "mkdir -p ~/backups"
   scp /c/temp/ArchiArk.bak fatih@77.216.148.203:~/backups/ArchiArk-initial.bak
   ```
3. SUNUCU'da önce araç klasörünü kontrol et: `docker exec mssql ls /opt/mssql-tools18/bin` (içinde `sqlcmd` olmalı; yalnızca `/opt/mssql-tools/bin` varsa yolu ve `-C` bayrağını ona göre değiştir). Sonra yedeği container'a koy ve bir yardımcı fonksiyon tanımla:
   ```bash
   docker exec mssql mkdir -p /var/opt/mssql/backup
   docker cp ~/backups/ArchiArk-initial.bak mssql:/var/opt/mssql/backup/ArchiArk-initial.bak
   docker exec -u root mssql chown mssql /var/opt/mssql/backup/ArchiArk-initial.bak
   # SA parolası container'ın kendi ortam değişkeninden okunur: komut satırında, kabuk geçmişinde ve ps çıktısında görünmez
   sqlcmd_sa() { docker exec -i mssql bash -c 'SQLCMDPASSWORD="${MSSQL_SA_PASSWORD:-$SA_PASSWORD}" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b "$@"' _ "$@"; }
   sqlcmd_sa -Q "SELECT @@VERSION"
   ```
   Son komut `Express Edition` içeren bir sürüm satırı yazmalı. `Login failed` derse SA parolası kurulumdan sonra `ALTER LOGIN` ile değiştirilmiş olabilir; o zaman `~/infra/.env` içindeki güncel parolayı kullanman gerekir.
4. Yedeğin içindeki dosya adlarını gör: `sqlcmd_sa -Q "RESTORE FILELISTONLY FROM DISK='/var/opt/mssql/backup/ArchiArk-initial.bak'"` → ilk iki satırın **LogicalName** değerlerini not et (veri ve log).
5. Geri yükle (`<veri>` ve `<log>` yerine 4. adımdaki adlar):
   ```bash
   sqlcmd_sa -Q "RESTORE DATABASE [ArchiArk] FROM DISK='/var/opt/mssql/backup/ArchiArk-initial.bak' WITH MOVE '<veri>' TO '/var/opt/mssql/data/ArchiArk.mdf', MOVE '<log>' TO '/var/opt/mssql/data/ArchiArk_log.ldf', REPLACE, STATS=10"
   sqlcmd_sa -Q "ALTER AUTHORIZATION ON DATABASE::[ArchiArk] TO sa"
   ```
6. Uygulama kullanıcısını oluştur. Parola `.env`'den kaynak yüklenmeden, düz metin olarak okunur:

```bash
DB_PASSWORD=$(grep '^DB_PASSWORD=' ~/apps/archiark/.env | cut -d= -f2-)
sqlcmd_sa <<SQL
CREATE LOGIN archiark_app WITH PASSWORD = '$DB_PASSWORD', CHECK_POLICY = ON;
GO
USE [ArchiArk];
CREATE USER archiark_app FOR LOGIN archiark_app;
ALTER ROLE db_datareader ADD MEMBER archiark_app;
ALTER ROLE db_datawriter ADD MEMBER archiark_app;
GO
SQL
```

   (Blok bilerek girintisizdir: girintili yapıştırırsan `SQL` kapanış satırı tanınmaz ve kabuk `>` isteminde takılır.)
7. Doğrula:
   ```bash
   sqlcmd_sa -d ArchiArk -Q "SELECT COUNT(*) AS kullanici FROM AspNetUsers; SELECT TOP 1 MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId DESC"
   SQLCMDPASSWORD="$DB_PASSWORD" docker exec -i -e SQLCMDPASSWORD mssql /opt/mssql-tools18/bin/sqlcmd -S localhost -U archiark_app -C -b -d ArchiArk -Q "SELECT COUNT(*) AS app_kullanicisi_ile FROM AspNetUsers"
   unset DB_PASSWORD
   ```
   Birincide kullanıcı sayısı > 0 ve son migration `20261201114247_mig_comment_owner_read`; ikincisi (uygulamanın kendi hesabıyla giriş) aynı sayıyı vermeli.
8. İsteğe bağlı: yedek dosyasını container'dan sil (`docker exec -u root mssql rm /var/opt/mssql/backup/ArchiArk-initial.bak`); `~/backups/` içindeki kopya kalsın.

### E) İlk açılış (Görev 7)
1. SUNUCU'da: `cd ~/apps/archiark && docker compose pull && docker compose up -d && docker compose logs --tail 30`. Beklenen: iki container `Up`, API günlüğünde `Now listening on: http://[::]:8080`.
2. Veritabanı girişini doğrula (API açılırken veritabanına dokunmaz, yanlış parola burada ortaya çıkar): `docker run --rm --network archiark_internal curlimages/curl -s -o /dev/null -w "%{http_code}\n" http://archiark-api:8080/api/Categories` → `200` (`500` = veritabanı bağlantısı/parola hatası; `docker compose logs archiark-api` bak).
3. Caddy'ye açmadan iç test: `docker run --rm --network web curlimages/curl -sI -H "Host: archiark.fatihaltuntas.com" http://archiark-web:8080/ | head -1` → `HTTP/1.1 200 OK`.

### F) Caddy bloğu (Görev 7)
1. SUNUCU'da `nano ~/infra/Caddyfile` ve `deploy/Caddyfile.snippet` içeriğini dosyanın sonuna ekle:
   ```
   archiark.fatihaltuntas.com {
       encode zstd gzip
       reverse_proxy archiark-web:8080
   }
   ```
2. `cd ~/infra && docker compose restart caddy && docker compose logs --tail 20 caddy` → sertifikanın alındığını gör (ilk seferde birkaç saniye sürebilir; DNS joker kaydı zaten var).
3. Tarayıcıda `https://archiark.fatihaltuntas.com` aç.

### G) Gecelik yedek (Görev 9)
`crontab -e` ve ekle:
```
0 3 * * * /home/fatih/apps/archiark/backup.sh >> /home/fatih/backups/backup.log 2>&1
```
Hemen dene: `~/apps/archiark/backup.sh && ls -lh ~/backups/` → bugünün tarihli `.bak` dosyası ve `backup ok` satırı. (Yedek sıkıştırmasızdır: Express sıkıştırma desteklemez.)

### H) Geri alma
`~/apps/archiark/.env` içinde `IMAGE_TAG=sha-<önceki 7 karakter>` yaz (GitHub → Packages'ta etiketleri gör), `docker compose up -d`. Otomatik yayına dönmek için satırı boşalt/sil ve tekrar `docker compose up -d`. (Etiket sabitliyken otomatik deploy yeni sürümü almaz.)

### I) Sonraki şema değişiklikleri (migration)
1. PC'de tünel: `ssh -N -L 14330:127.0.0.1:1433 fatih@77.216.148.203` (açık kalsın).
2. Başka bir terminalde (parola komut geçmişine yazılır; işin bitince `history -c` ya da PowerShell geçmişini temizle): `dotnet ef database update --project ArchiArk.DataAccess --startup-project ArchiArk.API --connection "Server=localhost,14330;Database=ArchiArk;User Id=sa;Password=<SA parolası>;TrustServerCertificate=True"`.
3. Sıra: önce migration'ı uygula, sonra yeni kodu yayınla (eski kod yeni sütunla çalışır, tersi çalışmaz).
