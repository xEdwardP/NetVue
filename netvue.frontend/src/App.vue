<script setup lang="ts">
  import { BookOpen, Plus, Search } from '@lucide/vue'
  import { computed, nextTick, onMounted, onUnmounted, ref, watch } from 'vue'
  import { Toaster, toast } from 'vue-sonner'
  import BookForm from './features/books/components/BookForm.vue'
  import BookList from './features/books/components/BookList.vue'
  import type { Book, BookStatus } from './features/books/models/book'
  import { createBook, deleteBook, getBooks, updateBook, updateBookStatus } from './features/books/data/books-api'

  const books = ref<Book[]>([])
  const bookToEdit = ref<Book | null>(null)
  const isLoading = ref(true)
  const hasLoadError = ref(false)
  const loadErrorToastId = 'catalog-load-error'
  const isSaving = ref(false)
  const isFormDirty = ref(false)
  const addFormVersion = ref(0)
  const params = new URLSearchParams(window.location.search)
  const searchQuery = ref(params.get('q') ?? '')
  const initialStatus = params.get('status')
  const statusFilter = ref<BookStatus | ''>(
    initialStatus === 'pending' || initialStatus === 'reading' || initialStatus === 'read' ? initialStatus : '',
  )
  const confirmationDialog = ref<HTMLDialogElement | null>(null)
  const confirmation = ref<{ title: string; message: string; buttonLabel: string; action: () => void } | null>(null)
  const tableViewport = ref<HTMLElement | null>(null)
  const tableOverflows = ref(false)

  const visibleBooks = computed(() => {
    const query = searchQuery.value.trim().toLocaleLowerCase('es')

    return books.value.filter(book =>
      (!statusFilter.value || book.status === statusFilter.value) &&
      (book.title.toLocaleLowerCase('es').includes(query) ||
        book.author.toLocaleLowerCase('es').includes(query)),
    )
  })

  watch(tableViewport, (viewport, _, onCleanup) => {
    if (!viewport) {
      tableOverflows.value = false
      return
    }

    const measureOverflow = () => {
      tableOverflows.value = viewport.scrollWidth > viewport.clientWidth
    }

    const observer = new ResizeObserver(measureOverflow)
    observer.observe(viewport)
    if (viewport.firstElementChild) observer.observe(viewport.firstElementChild)
    measureOverflow()
    onCleanup(() => observer.disconnect())
  }, { flush: 'post' })

  watch([searchQuery, statusFilter], ([query, status]) => {
    const url = new URL(window.location.href)

    if (query.trim()) url.searchParams.set('q', query.trim())
    else url.searchParams.delete('q')

    if (status) url.searchParams.set('status', status)
    else url.searchParams.delete('status')

    window.history.replaceState(window.history.state, '', url)
  })

  function warnBeforeLeaving(event: BeforeUnloadEvent) {
    event.preventDefault()
    event.returnValue = true
  }

  watch(isFormDirty, dirty => {
    if (dirty) window.addEventListener('beforeunload', warnBeforeLeaving)
    else window.removeEventListener('beforeunload', warnBeforeLeaving)
  }, { flush: 'sync' })

  onUnmounted(() => window.removeEventListener('beforeunload', warnBeforeLeaving))
  onMounted(() => loadBooks())

  async function loadBooks(restoreFocus = false) {
    isLoading.value = true
    hasLoadError.value = false

    try {
      books.value = await getBooks()
      toast.dismiss(loadErrorToastId)
    } catch {
      hasLoadError.value = true
      toast.error('No se pudo cargar el catálogo.', {
        id: loadErrorToastId,
        description: 'Comprueba que la API esté en ejecución y vuelve a intentarlo.',
        duration: 8000,
      })
    } finally {
      isLoading.value = false
    }

    if (restoreFocus) {
      await nextTick()
      document.getElementById(hasLoadError.value ? 'retry-load' : 'book-list-title')?.focus()
    }
  }

  async function askForConfirmation(title: string, message: string, buttonLabel: string, action: () => void) {
    confirmation.value = { title, message, buttonLabel, action }
    await nextTick()
    confirmationDialog.value?.showModal()
  }

  function acceptConfirmation() {
    const action = confirmation.value?.action
    confirmationDialog.value?.close()
    action?.()
  }

  function leaveForm(action: () => void) {
    if (isSaving.value) return

    if (isFormDirty.value) {
      askForConfirmation('¿Descartar los cambios?', 'Los cambios del formulario se perderán.', 'Descartar cambios', action)
      return
    }

    action()
  }

  async function focusEditAction(bookId: number, fallbackId = 'new-book') {
    await nextTick()
    const target = document.getElementById(`edit-book-${bookId}`) ?? document.getElementById(fallbackId)
    target?.focus()
  }

  async function runWrite(action: () => Promise<void>, errorMessage: string, successMessage: string) {
    if (isSaving.value) return false

    isSaving.value = true
    const toastId = toast.loading('Guardando cambios…')

    try {
      await action()
      toast.success(successMessage, { id: toastId })
      return true
    } catch {
      toast.error(errorMessage, { id: toastId, description: 'Vuelve a intentarlo.', duration: 8000 })
      return false
    } finally {
      isSaving.value = false
    }
  }

  async function addBook(details: Pick<Book, 'title' | 'author'>) {
    const added = await runWrite(async () => {
      books.value.push(await createBook(details))
      isFormDirty.value = false
      addFormVersion.value += 1
    }, 'No se pudo agregar el libro.', 'Libro agregado.')

    if (added) {
      await nextTick()
      if (document.activeElement === document.body) document.getElementById('book-title')?.focus()
    }
  }

  function startEditing(bookId: number) {
    if (bookToEdit.value?.id === bookId) {
      document.getElementById('book-title')?.focus()
      return
    }

    leaveForm(async () => {
      isFormDirty.value = false
      bookToEdit.value = books.value.find(book => book.id === bookId) ?? null
      await nextTick()
      document.getElementById('book-title')?.focus()
    })
  }

  function cancelEditing() {
    const bookId = bookToEdit.value?.id
    if (bookId === undefined) return

    leaveForm(() => {
      isFormDirty.value = false
      bookToEdit.value = null
      void focusEditAction(bookId)
    })
  }

  function startAdding() {
    leaveForm(async () => {
      isFormDirty.value = false
      bookToEdit.value = null
      addFormVersion.value += 1
      await nextTick()
      document.getElementById('book-title')?.focus()
    })
  }

  async function saveBook(bookId: number, details: Pick<Book, 'title' | 'author'>) {
    const saved = await runWrite(async () => {
      replaceBook(await updateBook(bookId, details))
      isFormDirty.value = false
      bookToEdit.value = null
    }, 'No se pudieron guardar los cambios.', 'Cambios guardados.')

    if (saved) await focusEditAction(bookId)
  }

  async function changeBookStatus(bookId: number, status: BookStatus) {
    const updated = await runWrite(async () => {
      replaceBook(await updateBookStatus(bookId, status))
    }, 'No se pudo cambiar el estado de lectura.', 'Estado de lectura actualizado.')

    if (updated) {
      await nextTick()
      if (document.activeElement === document.body) await focusEditAction(bookId, 'book-list-title')
    }
  }

  function confirmRemoval(bookId: number) {
    const book = books.value.find(book => book.id === bookId)
    if (!book || isSaving.value) return

    askForConfirmation('¿Eliminar este libro?', `“${book.title}” se eliminará del catálogo.`, 'Eliminar libro', () => {
      void removeBook(bookId)
    })
  }

  async function removeBook(bookId: number) {
    const removed = await runWrite(async () => {
      await deleteBook(bookId)
      books.value = books.value.filter(book => book.id !== bookId)

      if (bookToEdit.value?.id === bookId) {
        isFormDirty.value = false
        bookToEdit.value = null
      }
    }, 'No se pudo eliminar el libro.', 'Libro eliminado.')

    if (removed) {
      await nextTick()
      document.getElementById('book-list-title')?.focus()
    }
  }

  function replaceBook(updatedBook: Book) {
    books.value = books.value.map(book => book.id === updatedBook.id ? updatedBook : book)
  }
</script>

<template>
  <a
    class="sr-only focus:not-sr-only focus:fixed focus:top-3 focus:left-4 focus:z-50 focus:rounded-lg focus:bg-indigo-600 focus:px-4 focus:py-2 focus:text-white focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-indigo-400"
    href="#main-content"
  >
    Saltar al contenido
  </a>

  <Toaster
    theme="dark"
    position="bottom-right"
    container-aria-label="Notificaciones"
    :toast-options="{ closeButtonAriaLabel: 'Cerrar notificación' }"
    rich-colors
    close-button
  />

  <header class="border-b border-catalog-border bg-catalog-panel">
    <div class="mx-auto flex max-w-360 items-center gap-3 px-4 py-4 sm:px-8">
      <BookOpen class="size-7 text-indigo-400" aria-hidden="true" />
      <span class="text-xl font-semibold tracking-tight">NetVue</span>
    </div>
  </header>

  <main id="main-content" class="mx-auto max-w-360 px-4 py-7 sm:px-8 sm:py-10" tabindex="-1">
    <div class="mb-7 flex flex-wrap items-center justify-between gap-4">
      <h1 class="text-3xl font-bold tracking-tight sm:text-4xl">Catálogo de libros</h1>
      <button
        v-if="!isLoading && !hasLoadError"
        id="new-book"
        class="catalog-primary-button"
        type="button"
        :disabled="isSaving"
        @click="startAdding"
      >
        <Plus class="size-5" aria-hidden="true" />
        Nuevo libro
      </button>
    </div>

    <p v-if="isLoading" class="text-catalog-muted" role="status">Cargando libros…</p>
    <div v-else-if="hasLoadError" class="space-y-3">
      <p id="load-error-summary" class="text-sm text-catalog-muted">El catálogo no se pudo cargar.</p>
      <button
        id="retry-load"
        class="catalog-primary-button"
        type="button"
        aria-describedby="load-error-summary"
        @click="loadBooks(true)"
      >
        Reintentar carga
      </button>
    </div>

    <template v-else>
      <div class="grid items-start gap-5 lg:grid-cols-[minmax(0,1fr)_minmax(17rem,0.48fr)]">
        <section class="min-w-0 rounded-xl border border-catalog-border bg-catalog-panel" aria-labelledby="book-list-title">
          <div class="flex flex-wrap items-center justify-between gap-3 border-b border-catalog-border p-4 sm:p-5">
            <div>
              <h2 id="book-list-title" class="text-xl font-semibold" tabindex="-1">Libros</h2>
              <p class="text-sm text-catalog-muted" aria-live="polite" aria-atomic="true">
                {{ visibleBooks.length === 1 ? '1 libro' : `${visibleBooks.length} libros` }}
              </p>
            </div>
            <div class="flex w-full flex-wrap gap-3 sm:w-auto">
              <label class="relative min-w-36 flex-1">
                <span class="sr-only">Buscar por título o autor</span>
                <Search class="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-catalog-muted" aria-hidden="true" />
                <input v-model="searchQuery" class="catalog-input w-full pl-9" type="search" name="q" autocomplete="off" placeholder="Buscar libros…" />
              </label>
              <label class="min-w-36 flex-1 sm:flex-none">
                <span class="sr-only">Filtrar por estado</span>
                <select v-model="statusFilter" class="catalog-input w-full" name="status">
                  <option value="">Todos los estados</option>
                  <option value="pending">Pendiente</option>
                  <option value="reading">Leyendo</option>
                  <option value="read">Leído</option>
                </select>
              </label>
            </div>
          </div>

          <p v-if="tableOverflows" id="book-table-scroll-hint" class="px-4 pt-3 pb-2 text-sm text-catalog-muted">
            Desplázate horizontalmente para ver todas las columnas y acciones.
          </p>
          <div
            v-if="visibleBooks.length"
            ref="tableViewport"
            class="overflow-x-auto focus-visible:outline-2 focus-visible:-outline-offset-2 focus-visible:outline-indigo-400"
            :role="tableOverflows ? 'region' : undefined"
            :tabindex="tableOverflows ? 0 : undefined"
            :aria-labelledby="tableOverflows ? 'book-list-title' : undefined"
            :aria-describedby="tableOverflows ? 'book-table-scroll-hint' : undefined"
          >
            <BookList
              :books="visibleBooks"
              :selected-book-id="bookToEdit?.id"
              :busy="isSaving"
              @change-status="changeBookStatus"
              @remove="confirmRemoval"
              @edit="startEditing"
            />
          </div>
          <p v-else class="px-5 py-7 text-sm text-catalog-muted">
            {{ books.length ? 'No hay libros que coincidan con la búsqueda o el filtro.' : 'El catálogo está vacío. Agrega tu primer libro.' }}
          </p>
        </section>

        <section class="rounded-xl border border-catalog-border bg-catalog-panel p-4 sm:p-5" aria-labelledby="book-form-title">
          <h2 id="book-form-title" class="mb-5 text-xl font-semibold">
            {{ bookToEdit ? 'Editar libro' : 'Nuevo libro' }}
          </h2>
          <BookForm
            :key="bookToEdit?.id ?? `new-${addFormVersion}`"
            :book-to-edit="bookToEdit"
            :busy="isSaving"
            @add="addBook"
            @save="saveBook"
            @cancel="cancelEditing"
            @dirty-change="isFormDirty = $event"
          />
        </section>
      </div>
    </template>
  </main>

  <dialog
    ref="confirmationDialog"
    class="m-auto w-[calc(100%-2rem)] max-w-md overscroll-contain rounded-xl border border-catalog-border bg-catalog-panel p-6 text-catalog-text backdrop:bg-slate-950/70"
    aria-labelledby="confirmation-title"
    aria-describedby="confirmation-message"
    @close="confirmation = null"
  >
    <h2 id="confirmation-title" class="text-xl font-semibold">{{ confirmation?.title }}</h2>
    <p id="confirmation-message" class="mt-3 text-sm wrap-break-word text-catalog-muted">{{ confirmation?.message }}</p>
    <div class="mt-6 flex flex-wrap justify-end gap-3">
      <button
        class="min-h-11 cursor-pointer rounded-lg border border-catalog-border px-4 text-sm font-semibold hover:bg-slate-700"
        type="button"
        autofocus
        @click="confirmationDialog?.close()"
      >
        Volver
      </button>
      <button
        class="min-h-11 cursor-pointer rounded-lg bg-rose-700 px-4 text-sm font-semibold text-white hover:bg-rose-600"
        type="button"
        @click="acceptConfirmation"
      >
        {{ confirmation?.buttonLabel }}
      </button>
    </div>
  </dialog>
</template>
