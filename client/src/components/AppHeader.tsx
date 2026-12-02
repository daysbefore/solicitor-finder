import { Button, Header, HeaderGlobalBar, HeaderName, InlineLoading, Theme } from '@carbon/react'
import type { ScanRun } from '../api/types'
import { formatDateTime, formatNumber } from '../format'

interface Props {
  scan?: ScanRun
  scanError?: string
  isRunning: boolean
  onStartScan: () => void
}

export function AppHeader({ scan, scanError, isRunning, onStartScan }: Props) {
  return (
    <Theme theme="g100">
      <Header aria-label="Solicitor Finder">
        <HeaderName href="#report" prefix="">
          Solicitor Finder
        </HeaderName>
        <span className="header-note">Conveyancing solicitors by location</span>
        <HeaderGlobalBar>
          <div className="header-scan">
            <ScanSummary scan={scan} error={scanError} />
          </div>
          <Button size="lg" onClick={onStartScan} disabled={isRunning}>
            Scan now
          </Button>
        </HeaderGlobalBar>
      </Header>
    </Theme>
  )
}

function ScanSummary({ scan, error }: { scan?: ScanRun; error?: string }) {
  if (error) {
    return (
      <span className="header-note header-error" role="alert">
        {error}
      </span>
    )
  }

  if (!scan) {
    return <span className="header-note">No scan has run yet</span>
  }

  if (scan.status === 'Running') {
    return (
      <InlineLoading
        status="active"
        description={`Scan in progress · ${formatNumber(scan.listingsFound)} listings so far`}
      />
    )
  }

  if (scan.status === 'Failed') {
    return (
      <span className="header-note header-error" title={scan.error ?? undefined}>
        Last scan failed · {formatDateTime(scan.startedAt)}
      </span>
    )
  }

  return (
    <span className="header-note">
      Last scan {formatDateTime(scan.completedAt ?? scan.startedAt)} · {formatNumber(scan.listingsFound)} listings
    </span>
  )
}
