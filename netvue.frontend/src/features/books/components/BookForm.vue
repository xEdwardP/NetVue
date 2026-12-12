<script setup lang="ts">
  import { ref } from 'vue'

  const title = ref('')
  const author = ref('')

  const emit = defineEmits<{
    add: [book: { title: string; author: string }]
  }>()

  function submitBook() {
    const book = {
      title: title.value.trim(),
      author: author.value.trim(),
    }

    if (!book.title || !book.author) return

    emit('add', book)
    title.value = ''
    author.value = ''
  }
</script>

<template>
  <form @submit.prevent="submitBook">
    <div>
      <label for="book-title">Título</label>
      <input id="book-title" v-model="title" type="text" required />
    </div>

    <div>
      <label for="book-author">Autor</label>
      <input id="book-author" v-model="author" type="text" required />

      <button type="submit">Agregar libro</button>
    </div>
  </form>
</template>
