<script setup lang="ts">
  import { ref } from 'vue'
  import type { Book } from '../models/book'

  const emit = defineEmits<{
    add: [details: Pick<Book, 'title' | 'author'>]
    save: [bookId: number, details: Pick<Book, 'title' | 'author'>]
  }>()

  const props = defineProps<{
    bookToEdit?: Book | null
    busy?: boolean
  }>()

  const title = ref(props.bookToEdit?.title ?? '')
  const author = ref(props.bookToEdit?.author ?? '')

  function submitBook() {
    const details = {
      title: title.value.trim(),
      author: author.value.trim(),
    }

    if (!details.title || !details.author) return

    if (props.bookToEdit) {
      emit('save', props.bookToEdit.id, details)
      return
    }

    emit('add', details)
  }
</script>

<template>
  <form @submit.prevent="submitBook">
    <div>
      <label for="book-title">Título</label>
      <input id="book-title" v-model="title" type="text" :disabled="busy" required />
    </div>

    <div>
      <label for="book-author">Autor</label>
      <input id="book-author" v-model="author" type="text" :disabled="busy" required />

      <button type="submit" :disabled="busy">
        {{ bookToEdit ? 'Guardar cambios' : 'Agregar libro' }}
      </button>
    </div>
  </form>
</template>
