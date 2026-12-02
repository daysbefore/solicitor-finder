import { useState } from 'react'
import type { FormEvent } from 'react'
import {
  ActionableNotification,
  Button,
  InlineNotification,
  Modal,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableHeader,
  TableRow,
  TextInput,
} from '@carbon/react'
import { api } from '../api/client'
import type { LocationSummary } from '../api/types'
import { formatNumber } from '../format'
import { useApi } from '../hooks/useApi'

interface Props {
  dataVersion: number
  isScanning: boolean
  onChanged: () => void
  onStartScan: () => void
}

export function LocationsView({ dataVersion, isScanning, onChanged, onStartScan }: Props) {
  const locations = useApi(`locations:${dataVersion}`, (signal) => api.getLocations(signal))
  const [name, setName] = useState('')
  const [error, setError] = useState<string>()
  const [saving, setSaving] = useState(false)
  const [toRemove, setToRemove] = useState<LocationSummary>()

  const notScannedYet = locations.data?.filter((location) => location.solicitorCount === 0) ?? []

  async function add(event: FormEvent) {
    event.preventDefault()
    if (!name.trim()) return

    setSaving(true)
    setError(undefined)
    try {
      await api.addLocation(name)
      setName('')
      onChanged()
    } catch (caught) {
      setError((caught as Error).message)
    } finally {
      setSaving(false)
    }
  }

  async function confirmRemove() {
    if (!toRemove) return

    setError(undefined)
    try {
      await api.removeLocation(toRemove.id)
      onChanged()
    } catch (caught) {
      setError((caught as Error).message)
    } finally {
      setToRemove(undefined)
    }
  }

  return (
    <div className="narrow">
      <form className="add-form" onSubmit={add}>
        <TextInput
          id="new-location"
          labelText="Add a location"
          placeholder="Town, city or county"
          maxLength={100}
          value={name}
          onChange={(event) => setName(event.target.value)}
        />
        <Button type="submit" size="md" disabled={saving || !name.trim()}>
          Add
        </Button>
      </form>

      {(error ?? locations.error) && (
        <InlineNotification
          kind="error"
          lowContrast
          hideCloseButton
          className="wide-notification"
          title="That did not work."
          subtitle={error ?? locations.error}
        />
      )}

      {notScannedYet.length > 0 && (
        <ActionableNotification
          inline
          lowContrast
          hideCloseButton
          kind="info"
          className="wide-notification"
          title={notScannedYet.map((location) => location.name).join(', ')}
          subtitle={`${notScannedYet.length === 1 ? 'has' : 'have'} no solicitors yet. Run a scan to fetch them.`}
          actionButtonLabel={isScanning ? 'Scanning…' : 'Scan now'}
          onActionButtonClick={onStartScan}
        />
      )}

      {locations.data && (
        <TableContainer
          title="Locations to search"
          description="Each scan searches solicitors.com for conveyancing solicitors in these places. A region such as London is expanded into its towns automatically."
        >
          <Table size="md">
            <TableHead>
              <TableRow>
                <TableHeader>Location</TableHeader>
                <TableHeader>Offices found</TableHeader>
                <TableHeader>
                  <span className="visually-hidden">Actions</span>
                </TableHeader>
              </TableRow>
            </TableHead>
            <TableBody>
              {locations.data.map((location) => (
                <TableRow key={location.id}>
                  <TableCell>{location.name}</TableCell>
                  <TableCell>{formatNumber(location.solicitorCount)}</TableCell>
                  <TableCell className="cell-action">
                    <Button
                      kind="danger--ghost"
                      size="sm"
                      disabled={isScanning}
                      title={isScanning ? 'Locations cannot be removed while a scan is running' : undefined}
                      onClick={() => setToRemove(location)}
                    >
                      Remove
                    </Button>
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      <Modal
        open={toRemove !== undefined}
        danger
        size="sm"
        modalHeading={`Remove ${toRemove?.name ?? ''}?`}
        primaryButtonText="Remove"
        secondaryButtonText="Cancel"
        onRequestSubmit={confirmRemove}
        onRequestClose={() => setToRemove(undefined)}
      >
        <p>Solicitors found only under this location will be removed too.</p>
      </Modal>
    </div>
  )
}
