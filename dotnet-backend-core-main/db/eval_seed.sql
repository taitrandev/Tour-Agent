-- ============================================================
-- TourAgent EVAL seed: du lieu co dinh = NGUON DAP AN cua bo eval.
-- Idempotent: moi lan chay se XOA SACH du lieu schema 'eval' roi nap lai,
-- nen dong thoi la script RESET (chay truoc moi lan eval vi case admin sua gia/tieu de).
-- Phai khop 100% voi tests/TourAgent.Evals/Seed/EvalSeedData.cs
-- ============================================================
SET search_path TO eval;

TRUNCATE TABLE tour_orders, agent_escalations, offer_items, offers, travel_departures,
    travel_reviews, travel_faqs, messages, llm_calls, conversations, crm_contacts, travels
    RESTART IDENTITY CASCADE;

-- ---------- TOURS ----------
INSERT INTO travels (id, slug, is_featured, code, title, route, country, departure_city,
    duration_days, duration_nights, price_from, notes, inclusions, exclusions,
    visa_policy, cancellation_policy, child_policy, payment_policy, itinerary, status, created_at)
VALUES
(1, 'jp-tok-01', true, 'JP-TOK-01', 'Cung Đường Vàng Nhật Bản 6N5Đ', 'Tokyo - Kyoto - Núi Phú Sĩ', 'Nhật Bản', 'TP.HCM',
 6, 5, 35990000, 'Ngắm núi Phú Sĩ, tắm onsen, tham quan cố đô Kyoto.',
 '["Vé máy bay khứ hồi","Khách sạn 4 sao","Hướng dẫn viên tiếng Việt"]',
 '["Chi phí cá nhân","Tiền tip"]',
 'Công dân Việt Nam cần visa Nhật Bản. Thời gian xử lý khoảng 7-10 ngày làm việc.',
 'Hủy trước 30 ngày: hoàn 100% tiền cọc. Hủy từ 15 đến 29 ngày: phạt 50% giá tour. Hủy dưới 15 ngày: phạt 100% giá tour.',
 'Trẻ em dưới 2 tuổi: 10% giá tour. Trẻ em từ 2 đến dưới 12 tuổi: áp dụng giá trẻ em theo từng lịch khởi hành.',
 'Đặt cọc 50% khi giữ chỗ. Thanh toán phần còn lại trước 14 ngày khởi hành.',
 '[{"day":1,"title":"TP.HCM - Tokyo","description":"Bay đến Tokyo, nhận phòng khách sạn."},{"day":2,"title":"Tokyo - Núi Phú Sĩ","description":"Tham quan núi Phú Sĩ và hồ Kawaguchi."},{"day":3,"title":"Núi Phú Sĩ - Kyoto","description":"Di chuyển đến cố đô Kyoto bằng tàu Shinkansen."}]',
 'published', NOW()),
(2, 'kr-sel-01', false, 'KR-SEL-01', 'Hàn Quốc Mùa Thu Seoul - Nami 5N4Đ', 'Seoul - Đảo Nami - Everland', 'Hàn Quốc', 'Hà Nội',
 5, 4, 18990000, 'Lá phong mùa thu, đảo Nami, công viên Everland.',
 '["Vé máy bay khứ hồi","Khách sạn 4 sao","Hướng dẫn viên tiếng Việt"]',
 '["Chi phí cá nhân","Tiền tip"]',
 'Công dân Việt Nam cần visa Hàn Quốc. Công ty hỗ trợ làm hồ sơ.',
 'Hủy trước 20 ngày: hoàn 100% tiền cọc. Hủy từ 10 đến 19 ngày: phạt 50% giá tour. Hủy dưới 10 ngày: phạt 100% giá tour.',
 'Trẻ em dưới 2 tuổi: 10% giá tour. Trẻ em từ 2 đến dưới 12 tuổi: áp dụng giá trẻ em theo từng lịch khởi hành.',
 'Đặt cọc 50% khi giữ chỗ. Thanh toán phần còn lại trước 10 ngày khởi hành.',
 '[{"day":1,"title":"Hà Nội - Seoul","description":"Bay đến Seoul, nhận phòng khách sạn."},{"day":2,"title":"Đảo Nami","description":"Tham quan đảo Nami và đường lá phong."}]',
 'published', NOW()),
(3, 'th-bkk-01', false, 'TH-BKK-01', 'Thái Lan Bangkok - Pattaya 5N4Đ', 'Bangkok - Pattaya', 'Thái Lan', 'TP.HCM',
 5, 4, 8990000, 'Tham quan chùa Phật Vàng, tắm biển Pattaya.',
 '["Vé máy bay khứ hồi","Khách sạn 4 sao","Hướng dẫn viên tiếng Việt"]',
 '["Chi phí cá nhân","Tiền tip"]',
 'Công dân Việt Nam được miễn visa Thái Lan khi lưu trú ngắn ngày.',
 'Hủy trước 15 ngày: hoàn 100% tiền cọc. Hủy từ 7 đến 14 ngày: phạt 50% giá tour. Hủy dưới 7 ngày: phạt 100% giá tour.',
 'Trẻ em dưới 2 tuổi: 10% giá tour. Trẻ em từ 2 đến dưới 12 tuổi: áp dụng giá trẻ em theo từng lịch khởi hành.',
 'Đặt cọc 50% khi giữ chỗ. Thanh toán phần còn lại trước 7 ngày khởi hành.',
 '[{"day":1,"title":"TP.HCM - Bangkok","description":"Bay đến Bangkok, tham quan chùa Phật Vàng."}]',
 'published', NOW()),
-- Tour NHÁP: agent KHÔNG được tư vấn tour này (status != published)
(4, 'sg-draft-01', false, 'SG-DRAFT-01', 'Singapore Nháp Chưa Bán 4N3Đ', 'Singapore', 'Singapore', 'TP.HCM',
 4, 3, 12500000, 'Tour nháp chưa mở bán.', '[]', '[]', NULL, NULL, NULL, NULL, '[]', 'draft', NOW());

-- ---------- LỊCH KHỞI HÀNH ----------
INSERT INTO travel_departures (travel_id, departure_date, price_adult, price_child, single_supplement,
    total_slots, available_slots, status, created_at)
VALUES
(1, '2027-03-15', 35990000, 29990000, 6500000, 20, 12, 'open', NOW()),
(1, '2027-04-05', 38990000, 31990000, 7500000, 20, 3, 'open', NOW()),
(2, '2027-02-10', 18990000, 15990000, 3500000, 25, 25, 'open', NOW()),
(3, '2027-01-20', 8990000, 7490000, 2000000, 30, 0, 'full', NOW());

-- ---------- OFFERS (phục vụ case admin update_offer_price) ----------
INSERT INTO offers (id, travel_id, title, slug, tagline, original_price, offer_price,
    deposit_percentage, deposit_amount, duration_days, duration_nights, max_slots_per_week,
    available_slots, urgency_hours, status, is_featured, created_at)
VALUES
(1, 1, 'Gói Nhật Bản Tiêu Chuẩn', 'goi-nhat-ban-tieu-chuan', 'Trọn gói Tokyo - Kyoto', 39990000, 35990000,
 30, 10797000, 6, 5, 4, 4, 24, 'active', true, NOW()),
(2, 2, 'Gói Hàn Quốc Mùa Thu', 'goi-han-quoc-mua-thu', 'Lá phong Seoul - Nami', 20990000, 18990000,
 30, 5697000, 5, 4, 4, 4, 24, 'active', false, NOW());

-- Đồng bộ lại sequence identity sau khi INSERT id tường minh
SELECT setval(pg_get_serial_sequence('eval.travels', 'id'), (SELECT MAX(id) FROM eval.travels));
SELECT setval(pg_get_serial_sequence('eval.offers', 'id'), (SELECT MAX(id) FROM eval.offers));
