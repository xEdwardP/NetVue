export type BookStatus = 'pending' | 'reading' | 'read'

export interface Book {
  id: number
  title: string
  author: string
  status: BookStatus
}
