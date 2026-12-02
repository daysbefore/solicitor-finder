const numberFormat = new Intl.NumberFormat('en-GB')
const dateTimeFormat = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeStyle: 'short' })
const dateFormat = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium' })

export const formatNumber = (value: number) => numberFormat.format(value)
export const formatDateTime = (iso: string) => dateTimeFormat.format(new Date(iso))
export const formatDate = (iso: string) => dateFormat.format(new Date(iso))
export const formatRating = (rating: number | null) => (rating === null ? '–' : rating.toFixed(1))
export const formatPercent = (value: number) => `${value.toFixed(1)}%`
