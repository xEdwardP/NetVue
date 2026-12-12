import type { Book } from '../models/book'

export const sampleBooks: readonly Book[] = [
  { id: 1, title: 'El principito', author: 'Antoine de Saint-Exupéry', status: 'read' },
  { id: 2, title: 'Ficciones', author: 'Jorge Luis Borges', status: 'reading' },
  { id: 3, title: 'La tregua', author: 'Mario Benedetti', status: 'pending' },
]
