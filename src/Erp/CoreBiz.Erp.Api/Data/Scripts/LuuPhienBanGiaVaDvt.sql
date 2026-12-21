-- =========================================================================
-- Bổ sung cơ chế lưu phiên bản lịch sử (SCD Type 2) cho Đơn vị tính & Sản phẩm
-- Chạy an toàn nhiều lần (idempotent) trên PostgreSQL / Supabase
-- =========================================================================

ALTER TABLE public.don_vi_tinh
    ADD COLUMN IF NOT EXISTS la_ban_lich_su boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS ngay_hieu_luc timestamptz NOT NULL DEFAULT now();

ALTER TABLE public.san_pham_thuc_an
    ADD COLUMN IF NOT EXISTS la_ban_lich_su boolean NOT NULL DEFAULT false,
    ADD COLUMN IF NOT EXISTS ngay_hieu_luc timestamptz NOT NULL DEFAULT now();

DO $$
DECLARE
    r RECORD;
BEGIN
    -- Gỡ UNIQUE constraint/index toàn bảng cũ trên don_vi_tinh(ma_dvt)
    FOR r IN
        SELECT conname FROM pg_constraint
        WHERE conrelid = 'public.don_vi_tinh'::regclass AND contype = 'u'
          AND pg_get_constraintdef(oid) ILIKE '%(ma_dvt)%'
    LOOP
        EXECUTE format('ALTER TABLE public.don_vi_tinh DROP CONSTRAINT IF EXISTS %I', r.conname);
    END LOOP;

    FOR r IN
        SELECT indexname FROM pg_indexes
        WHERE schemaname = 'public' AND tablename = 'don_vi_tinh'
          AND indexdef ILIKE 'CREATE UNIQUE INDEX%'
          AND indexdef ILIKE '%(ma_dvt)%'
          AND indexdef NOT ILIKE '%WHERE%'
    LOOP
        EXECUTE format('DROP INDEX IF EXISTS public.%I', r.indexname);
    END LOOP;

    -- Gỡ UNIQUE constraint/index toàn bảng cũ trên san_pham_thuc_an(ma_san_pham)
    FOR r IN
        SELECT conname FROM pg_constraint
        WHERE conrelid = 'public.san_pham_thuc_an'::regclass AND contype = 'u'
          AND pg_get_constraintdef(oid) ILIKE '%(ma_san_pham)%'
    LOOP
        EXECUTE format('ALTER TABLE public.san_pham_thuc_an DROP CONSTRAINT IF EXISTS %I', r.conname);
    END LOOP;

    FOR r IN
        SELECT indexname FROM pg_indexes
        WHERE schemaname = 'public' AND tablename = 'san_pham_thuc_an'
          AND indexdef ILIKE 'CREATE UNIQUE INDEX%'
          AND indexdef ILIKE '%(ma_san_pham)%'
          AND indexdef NOT ILIKE '%WHERE%'
    LOOP
        EXECUTE format('DROP INDEX IF EXISTS public.%I', r.indexname);
    END LOOP;
END $$;

CREATE UNIQUE INDEX IF NOT EXISTS "IX_don_vi_tinh_ma_dvt_hieu_luc"
    ON public.don_vi_tinh (ma_dvt) WHERE dang_hoat_dong = true;

CREATE UNIQUE INDEX IF NOT EXISTS "IX_san_pham_thuc_an_ma_san_pham_hieu_luc"
    ON public.san_pham_thuc_an (ma_san_pham) WHERE dang_hoat_dong = true;

