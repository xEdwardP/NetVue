<script setup lang="ts">
  import { onMounted, ref } from 'vue'
  import BookForm from './features/books/components/BookForm.vue'
  import BookList from './features/books/components/BookList.vue'
  import type { Book, BookStatus } from './features/books/models/book'
  import { createBook, deleteBook, getBooks, updateBook, updateBookStatus } from './features/books/data/books-api'

  const books = ref<Book[]>([])
  const bookToEdit = ref<Book | null>(null)
  const isLoading = ref(true)
  const loadError = ref('')
  const isSaving = ref(false)
  const saveError = ref('')
  const addFormVersion = ref(0)

  onMounted(async () => {
    try {
      const loadedBooks = await getBooks()
      books.value = loadedBooks
    }
    catch {
      loadError.value = 'No se pudo cargar el catálogo de libros.'
    }
    finally {
      isLoading.value = false
    }
  })

  async function runWrite(action: () => Promise<void>, errorMessage: string) {
    if (isSaving.value) return

    isSaving.value = true
    saveError.value = ''

    try {
      await action()
    } catch {
      saveError.value = errorMessage
    } finally {
      isSaving.value = false
    }
  }

  function addBook(details: Pick<Book, 'title' | 'author'>) {
    return runWrite(async () => {
      books.value.push(await createBook(details))
      addFormVersion.value += 1
    }, 'No se pudo agregar el libro.')
  }

  function startEditing(bookId: number) {
    if (isSaving.value) return

    saveError.value = ''
    bookToEdit.value = books.value.find(book => book.id === bookId) ?? null
  }

  function saveBook(bookId: number, details: Pick<Book, 'title' | 'author'>) {
    return runWrite(async () => {
      replaceBook(await updateBook(bookId, details))
      bookToEdit.value = null
    }, 'No se pudieron guardar los cambios.')
  }

  function changeBookStatus(bookId: number, status: BookStatus) {
    return runWrite(async () => {
      replaceBook(await updateBookStatus(bookId, status))
    }, 'No se pudo cambiar el estado de lectura.')
  }

  function removeBook(bookId: number) {
    return runWrite(async () => {
      await deleteBook(bookId)
      books.value = books.value.filter(book => book.id !== bookId)

      if (bookToEdit.value?.id === bookId) {
        bookToEdit.value = null
      }
    }, 'No se pudo eliminar el libro.')
  }

  function replaceBook(updatedBook: Book) {
    books.value = books.value.map(book => book.id === updatedBook.id ? updatedBook : book)
  }
</script>

<template>
  <main>
    <h1>Catálogo de libros</h1>
    <p v-if="isLoading" role="status">Cargando libros...</p>
    <p v-else-if="loadError" role="alert">{{ loadError }}</p>

    <template v-else>
      <BookForm :key="bookToEdit?.id ?? `new-${addFormVersion}`"
                :book-to-edit="bookToEdit"
                :busy="isSaving"
                @add="addBook"
                @save="saveBook" />

      <p v-if="isSaving" role="status">Guardando libro...</p>
      <p v-if="saveError" role="alert">{{ saveError }}</p>

      <BookList :books="books"
                :busy="isSaving"
                @change-status="changeBookStatus"
                @remove="removeBook"
                @edit="startEditing" />
    </template>
  </main>
</template>
