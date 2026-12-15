<script setup lang="ts">
  import { computed, nextTick, ref, watch } from 'vue'
  import type { Book } from '../models/book'

  const emit = defineEmits<{
    add: [details: Pick<Book, 'title' | 'author'>]
    save: [bookId: number, details: Pick<Book, 'title' | 'author'>]
    cancel: []
    dirtyChange: [dirty: boolean]
  }>()

  const props = defineProps<{
    bookToEdit?: Book | null
    busy?: boolean
  }>()

  const initialTitle = props.bookToEdit?.title ?? ''
  const initialAuthor = props.bookToEdit?.author ?? ''
  const title = ref(initialTitle)
  const author = ref(initialAuthor)
  const showErrors = ref(false)
  const titleInvalid = computed(() => showErrors.value && !title.value.trim())
  const authorInvalid = computed(() => showErrors.value && !author.value.trim())
  const isDirty = computed(() => title.value !== initialTitle || author.value !== initialAuthor)

  watch(isDirty, dirty => emit('dirtyChange', dirty), { flush: 'sync' })

  async function submitBook() {
    if (props.busy) return

    const details = {
      title: title.value.trim(),
      author: author.value.trim(),
    }

    showErrors.value = true

    if (titleInvalid.value || authorInvalid.value) {
      await nextTick()
      document.getElementById(titleInvalid.value ? 'book-title' : 'book-author')?.focus()
      return
    }

    if (props.bookToEdit) {
      emit('save', props.bookToEdit.id, details)
      return
    }

    emit('add', details)
  }
</script>

<template>
  <form class="space-y-4" novalidate @submit.prevent="submitBook">
    <div class="grid gap-2 text-sm font-medium text-catalog-muted">
      <label for="book-title">Título</label>
      <input
        id="book-title"
        v-model="title"
        class="catalog-input w-full aria-invalid:border-rose-400"
        name="title"
        type="text"
        autocomplete="off"
        :aria-invalid="titleInvalid || undefined"
        :aria-describedby="titleInvalid ? 'book-title-error' : undefined"
        :disabled="busy"
        required
      />
      <p v-if="titleInvalid" id="book-title-error" class="text-rose-300" role="alert">
        Escribe el título del libro.
      </p>
    </div>

    <div class="grid gap-2 text-sm font-medium text-catalog-muted">
      <label for="book-author">Autor</label>
      <input
        id="book-author"
        v-model="author"
        class="catalog-input w-full aria-invalid:border-rose-400"
        name="author"
        type="text"
        autocomplete="off"
        :aria-invalid="authorInvalid || undefined"
        :aria-describedby="authorInvalid ? 'book-author-error' : undefined"
        :disabled="busy"
        required
      />
      <p v-if="authorInvalid" id="book-author-error" class="text-rose-300" role="alert">
        Escribe el autor del libro.
      </p>
    </div>

    <div class="flex flex-wrap justify-end gap-3 pt-2">
      <button
        v-if="bookToEdit"
        class="min-h-11 rounded-lg border border-catalog-border px-4 text-sm font-semibold text-catalog-muted enabled:cursor-pointer enabled:hover:bg-slate-700"
        type="button"
        :disabled="busy"
        @click="emit('cancel')"
      >
        Cancelar
      </button>
      <button class="catalog-primary-button" type="submit" :disabled="busy">
        {{ bookToEdit ? 'Guardar cambios' : 'Agregar libro' }}
      </button>
    </div>
  </form>
</template>
