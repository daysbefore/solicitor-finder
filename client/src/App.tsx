import { useCallback, useState, useSyncExternalStore } from 'react'
import { Tab, TabList, Tabs, Theme } from '@carbon/react'
import { AppHeader } from './components/AppHeader'
import { LocationsView } from './components/LocationsView'
import { ReportView } from './components/ReportView'
import { SolicitorsView } from './components/SolicitorsView'
import type { SolicitorPreset } from './components/SolicitorsView'
import { useScan } from './hooks/useScan'

const tabs = [
  { id: 'report', label: 'Report' },
  { id: 'solicitors', label: 'Solicitors' },
  { id: 'locations', label: 'Locations' },
] as const

type TabId = (typeof tabs)[number]['id']

function tabFromAddress(): TabId {
  const hash = window.location.hash.slice(1)
  return tabs.find((tab) => tab.id === hash)?.id ?? 'report'
}

function onAddressChange(callback: () => void) {
  window.addEventListener('hashchange', callback)
  return () => window.removeEventListener('hashchange', callback)
}

export default function App() {
  // The tab lives in the address (#solicitors), so refresh, shared links and the back button all work.
  const tab = useSyncExternalStore(onAddressChange, tabFromAddress)
  const [preset, setPreset] = useState<SolicitorPreset>({})

  // Bumped whenever the stored data may have changed; every page reloads when it does.
  const [dataVersion, setDataVersion] = useState(0)
  const reloadData = useCallback(() => setDataVersion((version) => version + 1), [])

  const { scan, error: scanError, isRunning, start } = useScan(reloadData)

  function showTab(next: TabId, nextPreset: SolicitorPreset = {}) {
    setPreset(nextPreset)
    window.location.hash = next
  }

  return (
    <>
      <AppHeader scan={scan} scanError={scanError} isRunning={isRunning} onStartScan={start} />

      <Theme theme="g10" className="shell">
        <nav className="tab-bar" aria-label="Sections">
          <Tabs
            selectedIndex={tabs.findIndex((item) => item.id === tab)}
            onChange={({ selectedIndex }) => showTab(tabs[selectedIndex].id)}
          >
            <TabList aria-label="Sections">
              {tabs.map((item) => (
                <Tab key={item.id}>{item.label}</Tab>
              ))}
            </TabList>
          </Tabs>
        </nav>

        <main className="page">
          {tab === 'report' && (
            <ReportView
              dataVersion={dataVersion}
              onViewNew={() => showTab('solicitors', { newOnly: true })}
              onViewLocation={(locationId) => showTab('solicitors', { locationId })}
            />
          )}
          {tab === 'solicitors' && <SolicitorsView dataVersion={dataVersion} preset={preset} />}
          {tab === 'locations' && (
            <LocationsView
              dataVersion={dataVersion}
              isScanning={isRunning}
              onChanged={reloadData}
              onStartScan={start}
            />
          )}
        </main>
      </Theme>
    </>
  )
}
