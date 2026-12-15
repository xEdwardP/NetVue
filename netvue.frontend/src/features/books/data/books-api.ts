import type { Book, BookStatus } from '../models/book'

const loadRetryDelays = [500, 1000, 2000, 4000]
const retryableLoadStatuses = [500, 502, 503, 504]

export async function getBooks(): Promise<Book[]> {
  for (let attempt = 0; ; attempt++) {
    const retryDelay = loadRetryDelays[attempt]
    const response = await fetch('/api/books').catch((error: unknown) => {
      if (retryDelay === undefined || !(error instanceof TypeError)) throw error
      return undefined
    })

    if (response?.ok) return response.json()

    if (response && (retryDelay === undefined || !retryableLoadStatuses.includes(response.status))) {
      throw new Error(`GET /api/books failed with HTTP ${response.status}`)
    }

    await new Promise<void>(resolve => setTimeout(resolve, retryDelay))
  }
}

export async function createBook(details: Pick<Book, 'title' | 'author'>): Promise<Book> {
  const response = await fetch('/api/books', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(details)
  })

  if (!response.ok) throw new Error(`POST /api/books failed with HTTP ${response.status}`)

  return response.json()
}

export async function updateBook(id: number, details: Pick<Book, 'title' | 'author'>,): Promise<Book> {
  const response = await sendBookRequest(`/api/books/${id}`, 'PUT', details)
  return response.json()
}

export async function updateBookStatus(id: number, status: BookStatus): Promise<Book> {
  const response = await sendBookRequest(`/api/books/${id}/status`, 'PATCH', { status })
  return response.json()
}

export async function deleteBook(id: number): Promise<void> {
  await sendBookRequest(`/api/books/${id}`, 'DELETE')
}

async function sendBookRequest(url: string, method: 'PUT' | 'PATCH' | 'DELETE', body?: object,): Promise<Response> {
  const response = await fetch(url, {
    method,
    ...(body === undefined ? {} : {
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body),
    }),
  })

  if (!response.ok) throw new Error(`${method} ${url} failed with HTTP ${response.status}`)
  return response
}
