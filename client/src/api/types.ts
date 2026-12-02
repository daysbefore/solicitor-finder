export type ScanStatus = 'Running' | 'Succeeded' | 'Failed'

export interface ScanRun {
  id: string
  startedAt: string
  completedAt: string | null
  status: ScanStatus
  listingsFound: number
  newSolicitors: number
  error: string | null
}

export interface LocationSummary {
  id: string
  name: string
  solicitorCount: number
}

export interface Solicitor {
  id: string
  name: string
  address: string
  postcode: string | null
  phone: string | null
  website: string | null
  profileUrl: string
  rating: number | null
  reviewCount: number
  qualityMarks: string[]
  isFeatured: boolean
  locations: string[]
  firstSeenAt: string
  lastSeenAt: string
  isNew: boolean
}

export interface PagedResult<T> {
  items: T[]
  total: number
  page: number
  pageSize: number
}

export type SolicitorSort = 'Name' | 'Rating' | 'Reviews' | 'Newest'

export interface SolicitorFilters {
  search: string
  locationId: string
  minRating: string
  newOnly: boolean
  sort: SolicitorSort
}

export interface LocationReport {
  id: string
  name: string
  offices: number
  averageRating: number | null
  accreditedPercent: number
  newOffices: number
}

export interface FirmRanking {
  name: string
  profileUrl: string
  rating: number
  reviewCount: number
  score: number
  offices: number
  locations: string[]
}

export interface FirmSize {
  name: string
  profileUrl: string
  offices: number
  locations: string[]
}

export interface Report {
  totalOffices: number
  totalFirms: number
  averageRating: number | null
  newOffices: number
  accreditedPercent: number
  locations: LocationReport[]
  topRatedFirms: FirmRanking[]
  largestFirms: FirmSize[]
}
