import { Checkbox, Search, Select, SelectItem } from '@carbon/react'
import type { LocationSummary, SolicitorFilters, SolicitorSort } from '../api/types'

interface Props {
  filters: SolicitorFilters
  locations: LocationSummary[]
  onChange: (change: Partial<SolicitorFilters>) => void
}

export function SolicitorFilterBar({ filters, locations, onChange }: Props) {
  return (
    <div className="filters" role="search">
      <div className="filters-search">
        <Search
          id="solicitor-search"
          size="md"
          labelText="Search solicitors"
          placeholder="Firm name, town or postcode"
          closeButtonLabelText="Clear search"
          value={filters.search}
          onChange={(event) => onChange({ search: event.target.value })}
        />
      </div>

      <Select
        id="solicitor-location"
        labelText="Location"
        value={filters.locationId}
        onChange={(event) => onChange({ locationId: event.target.value })}
      >
        <SelectItem value="" text="All locations" />
        {locations.map((location) => (
          <SelectItem key={location.id} value={location.id} text={location.name} />
        ))}
      </Select>

      <Select
        id="solicitor-rating"
        labelText="Minimum rating"
        value={filters.minRating}
        onChange={(event) => onChange({ minRating: event.target.value })}
      >
        <SelectItem value="" text="Any rating" />
        <SelectItem value="3" text="3 stars and up" />
        <SelectItem value="4" text="4 stars and up" />
        <SelectItem value="4.5" text="4.5 stars and up" />
        <SelectItem value="5" text="5 stars" />
      </Select>

      <Select
        id="solicitor-sort"
        labelText="Sort by"
        value={filters.sort}
        onChange={(event) => onChange({ sort: event.target.value as SolicitorSort })}
      >
        <SelectItem value="Name" text="Name (A to Z)" />
        <SelectItem value="Rating" text="Highest rating" />
        <SelectItem value="Reviews" text="Most reviews" />
        <SelectItem value="Newest" text="Newest first" />
      </Select>

      <div className="filters-checkbox">
        <Checkbox
          id="solicitor-new-only"
          labelText="Newly found only"
          checked={filters.newOnly}
          onChange={(_, { checked }) => onChange({ newOnly: checked })}
        />
      </div>
    </div>
  )
}
