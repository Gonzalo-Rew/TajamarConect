export function App() {
  return (
    <main
      style={{
        fontFamily: 'system-ui, -apple-system, sans-serif',
        maxWidth: '640px',
        margin: '3rem auto',
        padding: '0 1.5rem',
        color: '#111827',
      }}
    >
      <h1 style={{ margin: 0, fontSize: '1.75rem' }}>TajamarConnect</h1>
      <p style={{ margin: '0.5rem 0 0', color: '#4b5563' }}>
        Arquitectura base lista. Comienza definiendo la primera feature en{' '}
        <code>specs/features/</code> y <code>specs/openapi/api.yaml</code>.
      </p>
    </main>
  );
}
