import { useState } from 'react'
import {
  Button,
  DataTableSkeleton,
  Pagination,
  TableContainer,
  TableToolbar,
  TableToolbarContent,
} from '@carbon/react'
import { api } from '../api/client'
import type { SolicitorFilters } from '../api/types'
import { formatNumber } from '../format'
import { useApi } from '../hooks/useApi'
import { useDebounce } from '../hooks/useDebounce'
import { SolicitorFilterBar } from './SolicitorFilterBar'
import { SolicitorTable } from './SolicitorTable'

const pageSizes = [25, 50, 100]

/** Filters to start with, e.g. when arriving from a location on the report. */
export interface SolicitorPreset {
  locationId?: string
  newOnly?: boolean
}

interface Props {
  dataVersion: number
  preset: SolicitorPreset
}

export function SolicitorsView({ dataVersion, preset }: Props) {
  const [filters, setFilters] = useState<SolicitorFilters>({
    search: '',
    locationId: preset.locationId ?? '',
    minRating: '',
    newOnly: preset.newOnly ?? false,
    sort: preset.newOnly ? 'Newest' : 'Name',
  })
  const [page, setPage] = useState(1)
  const [pageSize, setPageSize] = useState(pageSizes[0])

  const search = useDebounce(filters.search, 300)
  const query: SolicitorFilters = { ...filters, search }

  const locations = useApi(`locations:${dataVersion}`, (signal) => api.getLocations(signal))

  const results = useApi(`solicitors:${JSON.stringify(query)}:${page}:${pageSize}:${dataVersion}`, (signal) =>
    api.searchSolicitors(query, page, pageSize, signal),
  )

  function updateFilters(change: Partial<SolicitorFilters>) {
    setFilters((current) => ({ ...current, ...change }))
    setPage(1)
  }

  const solicitors = results.data?.items ?? []
  const total = results.data?.total ?? 0

  return (
    <>
      <SolicitorFilterBar filters={filters} locations={locations.data ?? []} onChange={updateFilters} />

      {results.error && (
        <p className="message-error" role="alert">
          {results.error}
        </p>
      )}

      {!results.data && !results.error && <DataTableSkeleton columnCount={6} rowCount={10} showToolbar={false} />}

      {results.data && (
        <TableContainer
          title="Solicitors"
          description={`${formatNumber(total)} ${total === 1 ? 'office matches' : 'offices match'}`}
          aria-busy={results.loading}
          className={results.loading ? 'is-loading' : undefined}
        >
          <TableToolbar>
            <TableToolbarContent>
              <Button href={api.exportUrl(query)}>Export CSV</Button>
            </TableToolbarContent>
          </TableToolbar>

          {solicitors.length > 0 ? (
            <SolicitorTable solicitors={solicitors} />
          ) : (
            <p className="table-note">No solicitors match these filters.</p>
          )}

          <Pagination
            page={page}
            pageSize={pageSize}
            pageSizes={pageSizes}
            totalItems={total}
            onChange={(next) => {
              setPage(next.pageSize === pageSize ? next.page : 1)
              setPageSize(next.pageSize)
            }}
          />
        </TableContainer>
      )}
    </>
  )
}
