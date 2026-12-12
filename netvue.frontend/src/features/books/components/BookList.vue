<script setup lang="ts">
  import type { Book, BookStatus } from '../models/book'

  defineProps<{
    books: readonly Book[]
  }>()

  const statusLabels: Record<BookStatus, string> = {
    pending: 'Pendiente',
    reading: 'Leyendo',
    read: 'Leído',
  }
</script>

<template>
  <table>
    <thead>
      <tr>
        <th scope="col">Título</th>
        <th scope="col">Autor</th>
        <th scope="col">Estado</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="book in books" :key="book.id">
        <td>{{ book.title }}</td>
        <td>{{ book.author }}</td>
        <td>{{ statusLabels[book.status] }}</td>
      </tr>
    </tbody>
  </table>
</template>
