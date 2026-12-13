<script setup lang="ts">
  import { ref } from 'vue'
  import BookForm from './features/books/components/BookForm.vue'
  import BookList from './features/books/components/BookList.vue'
  import { sampleBooks } from './features/books/data/sample-books'
  import type { Book, BookStatus } from './features/books/models/book'

  const books = ref<Book[]>([...sampleBooks])
  const bookToEdit = ref<Book | null>(null)

  let nextBookId = Math.max(0, ...sampleBooks.map(book => book.id)) + 1

  function addBook({ title, author }: Pick<Book, 'title' | 'author'>) {
    books.value.push({
      id: nextBookId,
      title,
      author,
      status: 'pending'
    })

    nextBookId += 1
  }

  function changeBookStatus(bookId: number, status: BookStatus) {
    const book = books.value.find(book => book.id === bookId)

    if (book) book.status = status
  }

  function removeBook(bookId: number) {
    books.value = books.value.filter(book => book.id !== bookId)

    if (bookToEdit.value?.id === bookId) {
      bookToEdit.value = null
    }
  }

  function startEditing(bookId: number) {
    bookToEdit.value = books.value.find(book => book.id === bookId) ?? null
  }

  function saveBook(bookId: number, { title, author }: Pick<Book, 'title' | 'author'>) {
    const book = books.value.find(book => book.id === bookId)

    if (book) {
      book.title = title
      book.author = author
    }
    bookToEdit.value = null
  }
</script>

<template>
  <main>
    <h1>Catálogo de libros</h1>
    <BookForm :key="bookToEdit?.id ?? 'new'"
              :book-to-edit="bookToEdit"
              @add="addBook"
              @save="saveBook" />
    <BookList :books="books"
              @change-status="changeBookStatus"
              @remove="removeBook"
              @edit="startEditing" />
  </main>
</template>
