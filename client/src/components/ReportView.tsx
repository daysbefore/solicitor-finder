import {
  ActionableNotification,
  Link,
  ProgressBar,
  SkeletonText,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableHeader,
  TableRow,
  Tile,
} from '@carbon/react'
import { api } from '../api/client'
import type { FirmRanking, FirmSize, LocationReport, Report } from '../api/types'
import { formatNumber, formatPercent, formatRating } from '../format'
import { useApi } from '../hooks/useApi'
import { StarRating } from './StarRating'

interface Props {
  dataVersion: number
  onViewNew: () => void
  onViewLocation: (locationId: string) => void
}

export function ReportView({ dataVersion, onViewNew, onViewLocation }: Props) {
  const { data: report, error } = useApi(`report:${dataVersion}`, (signal) => api.getReport(signal))

  if (error) {
    return (
      <p className="message-error" role="alert">
        {error}
      </p>
    )
  }

  if (!report) return <SkeletonText paragraph lineCount={6} />

  if (report.totalOffices === 0) {
    return (
      <div className="empty">
        <h2>No solicitors yet</h2>
        <p>Press “Scan now” to search every location. The first scan takes a couple of minutes.</p>
      </div>
    )
  }

  return (
    <>
      {report.newOffices > 0 && (
        <ActionableNotification
          inline
          lowContrast
          hideCloseButton
          kind="info"
          className="wide-notification"
          title={`${formatNumber(report.newOffices)} newly found`}
          subtitle={`${report.newOffices === 1 ? 'solicitor has' : 'solicitors have'} appeared since the previous scan.`}
          actionButtonLabel="View"
          onActionButtonClick={onViewNew}
        />
      )}

      <Figures report={report} />

      <TableContainer title="Locations compared" description="Select a location to see its solicitors.">
        <LocationTable locations={report.locations} onViewLocation={onViewLocation} />
      </TableContainer>

      <div className="columns">
        <TableContainer
          title="Top-rated firms nationally"
          description="Ranked by a score that weighs the star rating by the number of reviews, so a firm with a handful of reviews does not outrank one with hundreds."
        >
          <TopRatedTable firms={report.topRatedFirms} />
        </TableContainer>

        <TableContainer title="Largest firms" description="Firms with the most offices across your locations.">
          <LargestTable firms={report.largestFirms} />
        </TableContainer>
      </div>
    </>
  )
}

function Figures({ report }: { report: Report }) {
  const figures = [
    { label: 'Offices', value: formatNumber(report.totalOffices) },
    { label: 'Firms', value: formatNumber(report.totalFirms) },
    { label: 'Average firm rating', value: formatRating(report.averageRating), unit: '/ 5' },
    { label: 'Conveyancing Quality Scheme', value: formatPercent(report.accreditedPercent), unit: 'of offices' },
  ]

  return (
    <dl className="figures">
      {figures.map((figure) => (
        <Tile key={figure.label}>
          <dt>{figure.label}</dt>
          <dd>
            {figure.value}
            {figure.unit && <span className="figure-unit"> {figure.unit}</span>}
          </dd>
        </Tile>
      ))}
    </dl>
  )
}

function LocationTable(props: { locations: LocationReport[]; onViewLocation: (locationId: string) => void }) {
  const mostOffices = Math.max(...props.locations.map((location) => location.offices))

  return (
    <Table size="md">
      <TableHead>
        <TableRow>
          <TableHeader>Location</TableHeader>
          <TableHeader className="bar-column">Offices</TableHeader>
          <TableHeader>Average rating</TableHeader>
          <TableHeader>Quality Scheme</TableHeader>
          <TableHeader>Newly found</TableHeader>
        </TableRow>
      </TableHead>
      <TableBody>
        {props.locations.map((location) => (
          <TableRow key={location.id}>
            <TableCell>
              <Link
                href="#solicitors"
                onClick={(event) => {
                  event.preventDefault()
                  props.onViewLocation(location.id)
                }}
              >
                {location.name}
              </Link>
            </TableCell>
            <TableCell>
              <div className="bar-cell">
                <span className="bar-value">{formatNumber(location.offices)}</span>
                <ProgressBar
                  label={`${location.name} offices`}
                  hideLabel
                  size="small"
                  value={location.offices}
                  max={mostOffices}
                />
              </div>
            </TableCell>
            <TableCell>
              <StarRating rating={location.averageRating} />
            </TableCell>
            <TableCell>{formatPercent(location.accreditedPercent)}</TableCell>
            <TableCell>{formatNumber(location.newOffices)}</TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}

function TopRatedTable({ firms }: { firms: FirmRanking[] }) {
  return (
    <Table size="md">
      <TableHead>
        <TableRow>
          <TableHeader>#</TableHeader>
          <TableHeader>Firm</TableHeader>
          <TableHeader>Rating</TableHeader>
          <TableHeader>Score</TableHeader>
        </TableRow>
      </TableHead>
      <TableBody>
        {firms.map((firm, index) => (
          <TableRow key={firm.profileUrl}>
            <TableCell>{index + 1}</TableCell>
            <TableCell>
              <FirmCell name={firm.name} profileUrl={firm.profileUrl} locations={firm.locations} />
            </TableCell>
            <TableCell className="nowrap">
              <StarRating rating={firm.rating} reviewCount={firm.reviewCount} />
            </TableCell>
            <TableCell>{firm.score.toFixed(2)}</TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}

function LargestTable({ firms }: { firms: FirmSize[] }) {
  if (firms.length === 0) {
    return <p className="table-note">No firm has more than one office in your locations.</p>
  }

  return (
    <Table size="md">
      <TableHead>
        <TableRow>
          <TableHeader>Firm</TableHeader>
          <TableHeader>Offices</TableHeader>
        </TableRow>
      </TableHead>
      <TableBody>
        {firms.map((firm) => (
          <TableRow key={firm.profileUrl}>
            <TableCell>
              <FirmCell name={firm.name} profileUrl={firm.profileUrl} locations={firm.locations} />
            </TableCell>
            <TableCell>{firm.offices}</TableCell>
          </TableRow>
        ))}
      </TableBody>
    </Table>
  )
}

function FirmCell(props: { name: string; profileUrl: string; locations: string[] }) {
  return (
    <div className="firm-cell">
      <Link href={props.profileUrl} target="_blank" rel="noreferrer">
        {props.name}
      </Link>
      <span className="muted">{props.locations.join(', ')}</span>
    </div>
  )
}
