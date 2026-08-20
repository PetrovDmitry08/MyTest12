import { useState } from 'react'
import './App.css'

function App() {
    const [response, setResponse] = useState<string>('')
    const [loading, setLoading] = useState(false)

    const sendRequest = async () => {
        setLoading(true)
        setResponse('')

        try {
            const res = await fetch('/api/weather')
            const data = await res.json()
            setResponse(JSON.stringify(data, null, 2))
        } catch (err) {
            setResponse(`❌ Error: ${err instanceof Error ? err.message : 'Unknown error'}`)
        } finally {
            setLoading(false)
        }
    }

    return (
        <div className="app">
            <h1>API Test</h1>

            <button onClick={sendRequest} disabled={loading}>
                {loading ? 'Loading...' : 'Send Request to /api/weather'}
            </button>

            <div className="response-container">
                {response && (
                    <pre className="response">{response}</pre>
                )}
            </div>
        </div>
    )
}

export default App