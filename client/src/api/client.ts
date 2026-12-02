import type {
  LocationSummary,
  PagedResult,
  Report,
  ScanRun,
  Solicitor,
  SolicitorFilters,
} from './types'

const baseUrl: string = import.meta.env.VITE_API_URL ?? 'http://localhost:5159'

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`${baseUrl}${path}`, init)
  } catch (error) {
    // A cancelled request is not a failure, so let the caller see it as it is.
    if (error instanceof DOMException && error.name === 'AbortError') throw error
    throw new Error('Could not reach the API. Check that it is running.')
  }

  const body = await response.text()

  if (!response.ok) {
    throw new Error(errorMessage(body) || `Request failed (${response.status}).`)
  }

  // Some replies, such as "scan started", have no body.
  return (body ? JSON.parse(body) : undefined) as T
}

function errorMessage(body: string): string {
  try {
    const problem = JSON.parse(body)
    return typeof problem === 'string' ? problem : (problem.title ?? '')
  } catch {
    return body
  }
}

function solicitorParams(filters: SolicitorFilters): URLSearchParams {
  const params = new URLSearchParams()
  if (filters.search.trim()) params.set('search', filters.search.trim())
  if (filters.locationId) params.set('locationId', filters.locationId)
  if (filters.minRating) params.set('minRating', filters.minRating)
  if (filters.newOnly) params.set('newOnly', 'true')
  params.set('sort', filters.sort)
  return params
}

export const api = {
  getReport: (signal?: AbortSignal) => request<Report>('/api/report', { signal }),

  searchSolicitors(filters: SolicitorFilters, page: number, pageSize: number, signal?: AbortSignal) {
    const params = solicitorParams(filters)
    params.set('page', String(page))
    params.set('pageSize', String(pageSize))
    return request<PagedResult<Solicitor>>(`/api/solicitors?${params}`, { signal })
  },

  exportUrl: (filters: SolicitorFilters) => `${baseUrl}/api/solicitors/export?${solicitorParams(filters)}`,

  getLocations: (signal?: AbortSignal) => request<LocationSummary[]>('/api/locations', { signal }),

  addLocation: (name: string) =>
    request<LocationSummary>('/api/locations', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name }),
    }),

  removeLocation: (id: string) => request<void>(`/api/locations/${id}`, { method: 'DELETE' }),

  getLatestScan: () => request<ScanRun | undefined>('/api/scans/latest'),

  startScan: () => request<void>('/api/scans', { method: 'POST' }),
}
