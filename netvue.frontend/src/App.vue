<script setup lang="ts">
  import BookList from './features/books/components/BookList.vue'
  import { sampleBooks } from './features/books/data/sample-books'
</script>

<template>
  <main>
    <h1>Catálogo de libros</h1>
    <BookList :books="sampleBooks" />
  </main>
</template>
