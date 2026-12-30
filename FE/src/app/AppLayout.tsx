import { Outlet } from 'react-router'

/** The app shell: header, navigation and the routed page. */
export function AppLayout() {
  return (
    <div className="min-h-dvh bg-surface text-fg">
      <main className="mx-auto w-full max-w-6xl px-4 py-8">
        <Outlet />
      </main>
    </div>
  )
}
