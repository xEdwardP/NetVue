<script setup lang="ts">
  import { CircleArrowRight, Pencil, Trash2 } from '@lucide/vue'
  import type { Book, BookStatus } from '../models/book'

  defineProps<{
    books: readonly Book[]
    selectedBookId?: number
    busy?: boolean
  }>()

  const statusLabels: Record<BookStatus, { label: string; style: string }> = {
    pending: { label: 'Pendiente', style: 'bg-amber-400/15 text-amber-200' },
    reading: { label: 'Leyendo', style: 'bg-indigo-400/20 text-indigo-200' },
    read: { label: 'Leído', style: 'bg-emerald-400/15 text-emerald-200' },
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
  <table class="w-full text-left text-sm" aria-labelledby="book-list-title">
    <thead class="border-b border-catalog-border bg-catalog-background/35 text-catalog-muted">
      <tr>
        <th class="px-4 py-3 font-semibold" scope="col">Título</th>
        <th class="px-4 py-3 font-semibold" scope="col">Autor</th>
        <th class="px-4 py-3 font-semibold" scope="col">Estado</th>
        <th class="px-4 py-3 text-right font-semibold" scope="col">Acciones</th>
      </tr>
    </thead>
    <tbody class="divide-y divide-catalog-border">
      <tr v-for="book in books" :key="book.id" :class="{ 'bg-indigo-400/10': book.id === selectedBookId }">
        <td class="min-w-28 px-4 py-3 font-semibold wrap-break-word">{{ book.title }}</td>
        <td class="min-w-28 px-4 py-3 wrap-break-word text-catalog-muted">{{ book.author }}</td>
        <td class="px-4 py-3">
          <span class="inline-flex rounded-full px-2.5 py-1 text-xs font-semibold" :class="statusLabels[book.status].style">
            {{ statusLabels[book.status].label }}
          </span>
        </td>
        <td class="px-4 py-3">
          <div class="flex justify-end gap-1.5">
            <button
              v-if="book.status !== 'read'"
              class="catalog-row-button"
              type="button"
              :disabled="busy"
              :title="`Marcar como ${statusLabels[nextStatus[book.status]].label.toLowerCase()}`"
              :aria-label="`Marcar ${book.title} como ${statusLabels[nextStatus[book.status]].label.toLowerCase()}`"
              @click="advanceStatus(book)"
            >
              <CircleArrowRight class="size-[18px] text-amber-300" aria-hidden="true" />
            </button>
            <button
              :id="`edit-book-${book.id}`"
              class="catalog-row-button"
              type="button"
              title="Editar"
              :aria-label="`Editar ${book.title}`"
              :disabled="busy"
              @click="emit('edit', book.id)"
            >
              <Pencil class="size-[18px] text-indigo-300" aria-hidden="true" />
            </button>
            <button
              class="catalog-row-button"
              type="button"
              title="Eliminar"
              :aria-label="`Eliminar ${book.title}`"
              :disabled="busy"
              @click="emit('remove', book.id)"
            >
              <Trash2 class="size-[18px] text-rose-300" aria-hidden="true" />
            </button>
          </div>
        </td>
      </tr>
    </tbody>
  </table>
</template>
