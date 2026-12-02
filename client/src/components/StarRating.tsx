import { formatNumber, formatRating } from '../format'

interface Props {
  rating: number | null
  reviewCount?: number
}

export function StarRating({ rating, reviewCount }: Props) {
  if (rating === null) {
    return <span className="muted">No reviews</span>
  }

  return (
    <span className="rating" aria-label={`${formatRating(rating)} out of 5`}>
      {formatRating(rating)} <span aria-hidden="true">★</span>
      {reviewCount !== undefined && <span className="muted"> ({formatNumber(reviewCount)})</span>}
    </span>
  )
}
