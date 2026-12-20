# NV Bilet

Docker Desktop-da nvprojectlab konteynerlərini işə sal. API http://localhost:5080 ünvanında olmalıdır. Sonra bu qovluqda npm ci (ilk dəfə) və npm run dev icra et. http://127.0.0.1:5173 ünvanını aç.

Vite /api sorğularını lokal backend-ə yönləndirir. Docker admin e-poçtu admin@nvprojectlab.local, şifrə ../../.env daxilində NV_ADMIN_PASSWORD dəyəridir. Sirrləri frontend-ə köçürmə.

Tədbirlər yalnız API vasitəsilə MSSQL-dən oxunur. Biletlərim bölməsində öz rezervasiyalarını idarə et. Rezervasiyalar və İstifadəçilər bölmələri Admin üçündür.

npm run build ilə TypeScript və Vite build yoxlamasını işə sal. Lokal istifadə üçün npm run dev kifayətdir.

