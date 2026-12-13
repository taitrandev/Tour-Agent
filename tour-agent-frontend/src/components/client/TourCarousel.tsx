import React, { useRef } from 'react';
import { Link } from 'react-router-dom';
import { ArrowRight, ChevronLeft, ChevronRight, Clock, MapPin, AlertCircle, RefreshCw } from 'lucide-react';
import type { TourSummary } from '../../types/tour';

const FALLBACK_TOUR_IMAGE =
  'https://images.unsplash.com/photo-1493976040374-85c8e12f0c0e?q=80&w=800&auto=format&fit=crop';

interface TourCarouselProps {
  tours: TourSummary[];
  isLoading: boolean;
  error: string | null;
  onRetry: () => void;
}

/**
 * Định dạng số tiền sang chuẩn tiền tệ VND.
 * @param amount Số tiền cần định dạng
 */
function formatPriceVnd(amount: number): string {
  return new Intl.NumberFormat('vi-VN').format(amount) + ' ₫';
}

/**
 * Tạo đường dẫn trang chi tiết tour từ code hoặc id của tour.
 * @param tour Thông tin tóm tắt tour
 */
function buildTourDetailPath(tour: TourSummary): string {
  const slug = (tour.code || String(tour.id)).trim().toLowerCase();
  return `/tour/${encodeURIComponent(slug)}`;
}

/**
 * Component Carousel hiển thị danh sách tour dạng trượt ngang bằng CSS Scroll-Snap.
 */
export const TourCarousel: React.FC<TourCarouselProps> = ({
  tours,
  isLoading,
  error,
  onRetry,
}) => {
  const trackRef = useRef<HTMLDivElement | null>(null);

  /**
   * Cuộn danh sách carousel sang trái hoặc sang phải một khoảng bằng chiều rộng card.
   * @param direction Hướng cuộn ('prev' | 'next')
   */
  const scrollCarousel = (direction: 'prev' | 'next'): void => {
    const container = trackRef.current;
    if (!container) return;

    const scrollAmount = Math.max(container.clientWidth * 0.8, 320);
    container.scrollBy({
      left: direction === 'next' ? scrollAmount : -scrollAmount,
      behavior: 'smooth',
    });
  };

  // Trạng thái đang tải dữ liệu: hiển thị thông báo cold-start Azure + Shimmer Skeleton (Zero-FOUC)
  if (isLoading) {
    return (
      <div className="space-y-6">
        <div className="flex justify-center">
          <div className="inline-flex items-center gap-2.5 px-4 py-2 rounded-full bg-slate-900/80 backdrop-blur-md border border-amber-500/35 text-amber-300 text-xs sm:text-sm font-medium shadow-lg">
            <span className="inline-block w-2 h-2 rounded-full bg-amber-400 animate-ping" />
            <span>Waiting for Azure Cloud Service to start...</span>
          </div>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {[1, 2, 3].map((skeletonIndex) => (
            <div
              key={skeletonIndex}
              className="glass-card rounded-2xl overflow-hidden border border-white/10 animate-pulse"
            >
              <div className="h-52 bg-slate-800/80" />
              <div className="p-5 space-y-3">
                <div className="h-3 w-1/3 bg-slate-800 rounded" />
                <div className="h-5 w-4/5 bg-slate-800 rounded" />
                <div className="h-4 w-2/3 bg-slate-800 rounded" />
                <div className="pt-4 border-t border-white/10 flex items-center justify-between">
                  <div className="h-6 w-28 bg-slate-800 rounded" />
                  <div className="h-9 w-24 bg-slate-800 rounded-xl" />
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    );
  }

  // Trạng thái lỗi tải dữ liệu: hiển thị thông báo lỗi rõ ràng kèm nút thử lại
  if (error) {
    return (
      <div className="glass-card rounded-2xl p-8 border border-rose-500/30 text-center max-w-xl mx-auto">
        <AlertCircle className="w-10 h-10 text-rose-400 mx-auto mb-3" />
        <h3 className="text-lg font-semibold text-white mb-1">
          Không thể tải danh sách tour
        </h3>
        <p className="text-sm text-slate-400 mb-5">{error}</p>
        <button
          type="button"
          onClick={onRetry}
          className="inline-flex items-center gap-2 px-4 py-2.5 rounded-xl bg-amber-500/20 hover:bg-amber-500/30 text-amber-300 border border-amber-500/40 text-sm font-semibold transition"
        >
          <RefreshCw className="w-4 h-4" />
          <span>Thử lại</span>
        </button>
      </div>
    );
  }

  // Trạng thái không có tour nào từ API
  if (tours.length === 0) {
    return (
      <div className="glass-card rounded-2xl p-8 border border-white/10 text-center max-w-xl mx-auto">
        <p className="text-slate-300 text-sm">
          Hiện chưa có hành trình nào đang mở bán. Vui lòng quay lại sau hoặc hỏi AI Sakura để được tư vấn thêm.
        </p>
      </div>
    );
  }

  return (
    <div className="relative group/carousel">
      {/* Nút điều hướng Prev / Next trên màn hình lớn */}
      {tours.length > 1 && (
        <>
          <button
            type="button"
            onClick={() => scrollCarousel('prev')}
            aria-label="Xem tour trước"
            className="hidden md:flex items-center justify-center w-11 h-11 rounded-full bg-slate-900/90 hover:bg-amber-500 text-slate-200 hover:text-[#080c14] border border-white/15 hover:border-amber-400 shadow-lg absolute -left-4 top-1/2 -translate-y-1/2 z-10 transition-all"
          >
            <ChevronLeft className="w-5 h-5" />
          </button>
          <button
            type="button"
            onClick={() => scrollCarousel('next')}
            aria-label="Xem tour tiếp theo"
            className="hidden md:flex items-center justify-center w-11 h-11 rounded-full bg-slate-900/90 hover:bg-amber-500 text-slate-200 hover:text-[#080c14] border border-white/15 hover:border-amber-400 shadow-lg absolute -right-4 top-1/2 -translate-y-1/2 z-10 transition-all"
          >
            <ChevronRight className="w-5 h-5" />
          </button>
        </>
      )}

      {/* Danh sách Carousel ngang dùng CSS Scroll-Snap */}
      <div
        ref={trackRef}
        className="flex gap-6 overflow-x-auto snap-x snap-mandatory scroll-smooth pb-4"
      >
        {tours.map((tour) => {
          const detailPath = buildTourDetailPath(tour);
          const durationLabel = `${tour.durationDays}N${tour.durationNights}Đ`;

          return (
            <Link
              key={tour.id}
              to={detailPath}
              target="_blank"
              rel="noopener noreferrer"
              className="snap-start shrink-0 w-[85%] sm:w-[calc(50%-0.75rem)] lg:w-[calc((100%-3rem)/3)] glass-card rounded-2xl overflow-hidden flex flex-col group border border-white/10 hover:border-amber-500/50 transition-all duration-300 hover:-translate-y-1"
            >
              {/* Hình ảnh tour & Badges */}
              <div className="relative h-52 overflow-hidden bg-slate-900">
                <img
                  src={tour.imageUrl || FALLBACK_TOUR_IMAGE}
                  alt={tour.name}
                  className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-500"
                  loading="lazy"
                />
                <div className="absolute inset-0 bg-gradient-to-t from-[#080c14] via-[#080c14]/25 to-transparent" />

                {/* Thời lượng tour */}
                <div className="absolute top-3 right-3">
                  <span className="px-2.5 py-1 rounded-lg text-xs font-bold bg-slate-950/85 backdrop-blur-md text-amber-300 border border-amber-500/30 flex items-center gap-1">
                    <Clock className="w-3.5 h-3.5" />
                    {durationLabel}
                  </span>
                </div>

                {/* Mã code tour */}
                {tour.code && (
                  <div className="absolute bottom-3 left-3">
                    <span className="text-[11px] font-mono uppercase tracking-wider text-slate-200 bg-slate-950/80 px-2.5 py-1 rounded-md border border-white/15">
                      {tour.code}
                    </span>
                  </div>
                )}
              </div>

              {/* Nội dung thông tin cơ bản */}
              <div className="p-5 flex-1 flex flex-col justify-between space-y-4">
                <div className="space-y-2">
                  {/* Điểm đến */}
                  {tour.destination && (
                    <div className="flex items-center gap-1.5 text-xs text-slate-400">
                      <MapPin className="w-3.5 h-3.5 text-amber-400 shrink-0" />
                      <span className="truncate">{tour.destination}</span>
                    </div>
                  )}

                  {/* Tên tour */}
                  <h3 className="font-display text-xl font-bold text-white leading-snug line-clamp-2 group-hover:text-amber-300 transition-colors">
                    {tour.name}
                  </h3>
                </div>

                {/* Giá & Nút xem chi tiết */}
                <div className="pt-4 border-t border-white/10 flex items-center justify-between gap-3">
                  <div>
                    <span className="text-[11px] text-slate-400 block">Giá từ</span>
                    <span className="text-lg font-bold text-gold-gradient">
                      {formatPriceVnd(tour.priceFrom)}
                    </span>
                  </div>

                  <span className="px-3.5 py-2 rounded-xl text-xs font-semibold bg-amber-500/15 group-hover:bg-amber-500 text-amber-300 group-hover:text-[#080c14] border border-amber-500/30 flex items-center gap-1.5 transition-colors">
                    <span>Xem chi tiết</span>
                    <ArrowRight className="w-3.5 h-3.5" />
                  </span>
                </div>
              </div>
            </Link>
          );
        })}
      </div>
    </div>
  );
};
