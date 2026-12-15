<script setup lang="ts">
  import type { Book, BookStatus } from '../models/book'

  defineProps<{
    books: readonly Book[]
    busy?: boolean
  }>()

  const statusLabels: Record<BookStatus, string> = {
    pending: 'Pendiente',
    reading: 'Leyendo',
    read: 'Leído',
  }

  const emit = defineEmits<{
    changeStatus: [bookId: number, status: BookStatus]
    remove: [bookId: number]
    edit: [bookId: number]
  }>()

  const nextStatus: Record<'pending' | 'reading', BookStatus> = {
    pending: 'reading',
    reading: 'read',
  }

  function advanceStatus(book: Book) {
    if (book.status === 'read') return

    emit('changeStatus', book.id, nextStatus[book.status])
  }
</script>

<template>
  <table>
    <thead>
      <tr>
        <th scope="col">Título</th>
        <th scope="col">Autor</th>
        <th scope="col">Estado</th>
        <th scope="col">Acciones</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="book in books" :key="book.id">
        <td>{{ book.title }}</td>
        <td>{{ book.author }}</td>
        <td>{{ statusLabels[book.status] }}</td>
        <td>
          <button v-if="book.status !== 'read'" type="button" :disabled="busy" @click="advanceStatus(book)">
            Marcar como {{ statusLabels[nextStatus[book.status]].toLowerCase() }}
          </button>
          <button type="button" :disabled="busy" @click="emit('remove', book.id)">Eliminar</button>
          <button type="button" :disabled="busy" @click="emit('edit', book.id)">Editar</button>
        </td>
      </tr>
    </tbody>
  </table>
</template>
