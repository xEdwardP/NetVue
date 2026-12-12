<script setup lang="ts">
  import { ref } from 'vue'
  import BookForm from './features/books/components/BookForm.vue'
  import BookList from './features/books/components/BookList.vue'
  import { sampleBooks } from './features/books/data/sample-books'
  import type { Book } from './features/books/models/book'

  const books = ref<Book[]>([...sampleBooks])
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
</script>

<template>
  <main>
    <h1>Catálogo de libros</h1>
    <BookForm @add="addBook" />
    <BookList :books="books" />
  </main>
</template>
