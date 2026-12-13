import React, { useState, useEffect, useCallback } from 'react';
import { TourCarousel } from '../components/client/TourCarousel';
import { fetchJson } from '../api/client';
import { API_ROUTES } from '../constants/apiRoutes';
import type { SearchToursResult, TourSummary } from '../types/tour';


const DEFAULT_REVIEWS = [
  {
    name: 'Chị Lan Hương',
    role: 'Marketing Lead (TP.HCM)',
    content:
      'Chuyến đi thật sự chữa lành sau chuỗi ngày OT ngập đầu. Khách sạn Onsen view hồ Kawaguchi đẹp mê mẩn, thịt bò Hida nướng thơm béo ngậy. Hướng dẫn viên chu đáo từng li từng tí.',
  },
  {
    name: 'Anh Tuấn Minh',
    role: 'Software Engineer (Hà Nội)',
    content:
      'Hồ sơ visa của mình làm tự do ban đầu rất lo bị trượt, may nhờ đội ngũ hỗ trợ nhiệt tình và có cam kết hoàn 100% nên rất yên tâm. 5 ngày sau nhận visa trong tay, đi tour suôn sẻ 10/10.',
  },
  {
    name: 'Chị Hoàng Yến',
    role: 'HR Manager (Đà Nẵng)',
    content:
      'Thích nhất là con AI Sakura tư vấn ngay lúc 12h đêm khi mình rảnh tra lịch bay, thông tin trả lời chính xác từng ngày khởi hành. Đặt cọc 30% giữ chỗ nhanh chóng.',
  },
];

/**
 * Trang Landing Page giới thiệu doanh nghiệp và các hành trình du lịch tinh hoa (Corporate Landing Page).
 */
export const LandingPage: React.FC = () => {
  const [tours, setTours] = useState<TourSummary[]>([]);
  const [isLoadingTours, setIsLoadingTours] = useState<boolean>(true);
  const [toursError, setToursError] = useState<string | null>(null);

  /**
   * Tải danh sách tour từ API tìm kiếm để hiển thị tại carousel trang chủ.
   */
  const loadTours = useCallback(async () => {
    setIsLoadingTours(true);
    setToursError(null);
    try {
      const res = await fetchJson<SearchToursResult>(API_ROUTES.TRAVELS.SEARCH);
      setTours(Array.isArray(res?.items) ? res.items : []);
    } catch (err) {
      const message = err instanceof Error ? err.message : 'Lỗi kết nối máy chủ.';
      setToursError(message);
    } finally {
      setIsLoadingTours(false);
    }
  }, []);

  useEffect(() => {
    loadTours();
  }, [loadTours]);



  const reviews = DEFAULT_REVIEWS;

  return (
    <div className="bg-[#080c14] text-slate-100 min-h-screen selection:bg-amber-500 selection:text-black font-sans">

      {/* [SECTION 1] HERO SECTION + FEATURED TOURS CAROUSEL */}
      <section id="tours" className="relative min-h-[90vh] flex flex-col justify-center overflow-hidden pt-16 pb-20">
        {/* Background Overlay */}
        <div className="absolute inset-0 z-0">
          <img
            src="https://images.unsplash.com/photo-1493976040374-85c8e12f0c0e?q=80&w=1600&auto=format&fit=crop"
            alt="Núi Phú Sĩ và Cổng Torii Nhật Bản"
            className="w-full h-full object-cover object-center transform scale-105 transition-transform duration-1000 ease-out"
          />
          <div className="absolute inset-0 bg-gradient-to-t from-[#080c14] via-[#080c14]/65 to-[#080c14]/45" />
        </div>

        <div className="relative z-10 w-full max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          {/* Main Heading */}
          <div className="max-w-5xl mx-auto text-center mb-12">
            <h1 className="font-display text-4xl sm:text-6xl lg:text-7xl font-bold text-white tracking-tight leading-[1.1]">
              Hành Trình Chữa Lành Tâm Hồn<br />
              <span className="text-gold-gradient">Dành Riêng Cho Dân Văn Phòng</span>
            </h1>
          </div>

          {/* Tour Carousel nằm ngay trên nền Hero */}
          <div className="max-w-6xl mx-auto">
            <TourCarousel
              tours={tours}
              isLoading={isLoadingTours}
              error={toursError}
              onRetry={loadTours}
            />
          </div>
        </div>
      </section>

      {/* [SECTION 2] SOCIAL PROOF BAR */}
      <section className="py-14 bg-[#0f172a]/60 border-y border-white/5 relative">
        <div className="max-w-7xl mx-auto px-4 sm:px-6">
          <div className="text-center mb-8">
            <span className="text-xs uppercase tracking-widest text-amber-400 font-semibold">
              Trải Nghiệm Khách Hàng Thực Tế
            </span>
            <h2 className="font-display text-3xl font-bold text-white mt-1">
              Cảm Nhận Từ Những Người Bạn Đồng Hành
            </h2>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            {reviews.map((item, idx) => (
              <div key={idx} className="glass-panel p-6 rounded-2xl flex flex-col justify-between">
                <div>
                  <div className="flex text-amber-400 text-sm mb-3">★★★★★</div>
                  <p className="text-slate-300 text-sm italic leading-relaxed mb-4">
                    "{item.content}"
                  </p>
                </div>
                <div className="flex items-center gap-3 pt-3 border-t border-white/10">
                  <div className="w-10 h-10 rounded-full bg-amber-500/20 text-amber-400 flex items-center justify-center font-bold text-sm">
                    {item.name.charAt(0).toUpperCase()}
                  </div>
                  <div>
                    <div className="text-sm font-semibold text-white">{item.name}</div>
                    <div className="text-xs text-slate-400">{item.role}</div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* [SECTION 5] GODFATHER GUARANTEE */}
      <section id="godfather" className="py-20 max-w-5xl mx-auto px-4 sm:px-6">
        <div className="glass-panel-gold rounded-3xl p-8 sm:p-12 gold-border-glow text-center space-y-6">
          <div className="w-16 h-16 rounded-2xl bg-amber-500/20 text-amber-400 flex items-center justify-center text-3xl mx-auto border border-amber-500/40">
            🛡️
          </div>
          <h2 className="font-display text-3xl sm:text-5xl font-bold text-white">
            3 Lớp Cam Kết Godfather Tuyệt Đối
          </h2>
          <p className="text-slate-300 text-sm sm:text-base max-w-2xl mx-auto leading-relaxed">
            Chúng tôi loại bỏ 100% rủi ro cho bạn với chính sách Godfather được cam kết bằng văn bản hợp đồng pháp lý:
          </p>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 text-left pt-4">
            <div className="p-5 rounded-2xl bg-slate-900/80 border border-white/5 space-y-2">
              <span className="text-amber-400 font-bold text-lg block">Lớp 1: Rớt Visa Hoàn 100%</span>
              <p className="text-xs text-slate-300 leading-relaxed">
                Hoàn trả toàn bộ 100% tiền cọc và lệ phí visa trong 3 ngày nếu hồ sơ không được duyệt. Không thu bất kỳ khoản phí phạt nào.
              </p>
            </div>
            <div className="p-5 rounded-2xl bg-slate-900/80 border border-white/5 space-y-2">
              <span className="text-amber-400 font-bold text-lg block">Lớp 2: Đúng Chuẩn Khách Sạn</span>
              <p className="text-xs text-slate-300 leading-relaxed">
                Cam kết đúng chuẩn khách sạn 3-4 sao trung tâm, view Onsen truyền thống. Nếu không đúng cam kết, bồi hoàn ngay 5.000.000₫/khách.
              </p>
            </div>
            <div className="p-5 rounded-2xl bg-slate-900/80 border border-white/5 space-y-2">
              <span className="text-amber-400 font-bold text-lg block">Lớp 3: Hỗ Trợ 24/7 Bằng AI & Sale</span>
              <p className="text-xs text-slate-300 leading-relaxed">
                Đồng hành cùng khách hàng từ trước chuyến đi, phiên dịch menu tiếng Nhật, hướng dẫn mua sắm qua kênh chat riêng.
              </p>
            </div>
          </div>
        </div>
      </section>

    </div>
  );
};
