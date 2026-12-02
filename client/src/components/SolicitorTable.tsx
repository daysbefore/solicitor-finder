import { Link, Table, TableBody, TableCell, TableHead, TableHeader, TableRow, Tag } from '@carbon/react'
import type { Solicitor } from '../api/types'
import { formatDate } from '../format'
import { StarRating } from './StarRating'

export function SolicitorTable({ solicitors }: { solicitors: Solicitor[] }) {
  return (
    <Table size="md">
      <TableHead>
        <TableRow>
          <TableHeader>Firm</TableHeader>
          <TableHeader>Address</TableHeader>
          <TableHeader>Phone</TableHeader>
          <TableHeader>Rating</TableHeader>
          <TableHeader>Location</TableHeader>
          <TableHeader>First seen</TableHeader>
        </TableRow>
      </TableHead>
      <TableBody>
        {solicitors.map((solicitor) => (
          <SolicitorRow key={solicitor.id} solicitor={solicitor} />
        ))}
      </TableBody>
    </Table>
  )
}

function SolicitorRow({ solicitor }: { solicitor: Solicitor }) {
  return (
    <TableRow>
      <TableCell>
        <div className="firm-tags">
          <Link href={solicitor.profileUrl} target="_blank" rel="noreferrer">
            {solicitor.name}
          </Link>
          {solicitor.isNew && (
            <Tag type="blue" size="sm">
              New
            </Tag>
          )}
          {solicitor.qualityMarks.map((mark) => (
            <Tag key={mark} type="gray" size="sm" title={mark}>
              {shortMark(mark)}
            </Tag>
          ))}
        </div>
        {solicitor.website && (
          <Link href={solicitor.website} target="_blank" rel="noreferrer" size="sm">
            Website
          </Link>
        )}
      </TableCell>
      <TableCell>{solicitor.address}</TableCell>
      <TableCell className="nowrap">
        {solicitor.phone ? <Link href={`tel:${solicitor.phone}`}>{solicitor.phone}</Link> : '–'}
      </TableCell>
      <TableCell className="nowrap">
        <StarRating rating={solicitor.rating} reviewCount={solicitor.reviewCount} />
      </TableCell>
      <TableCell>{solicitor.locations.join(', ')}</TableCell>
      <TableCell className="nowrap">{formatDate(solicitor.firstSeenAt)}</TableCell>
    </TableRow>
  )
}

function shortMark(mark: string): string {
  return mark.includes('Conveyancing Quality Scheme') ? 'Quality Scheme' : mark
}
