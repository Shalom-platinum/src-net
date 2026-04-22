/**
 * Example API utility for making HTTP requests to the backend API.
 * Replace 'localhost:5000' with your actual API endpoint.
 */

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000'

export async function fetchFromApi<T>(
  endpoint: string,
  options?: RequestInit
): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${endpoint}`, {
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers,
    },
    ...options,
  })

  if (!response.ok) {
    throw new Error(`API error: ${response.statusText}`)
  }

  return response.json()
}

export async function getHealth(): Promise<{ Status: string }> {
  return fetchFromApi('/health')
}
