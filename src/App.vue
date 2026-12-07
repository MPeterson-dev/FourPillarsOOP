<script setup>
import { ref } from "vue";
import Inheritance from "./components/Inheritance.vue";
import Encapsulation from "./components/Encapsulation.vue";
import Polymorphism from "./components/Polymorphism.vue";
import Abstraction from "./components/Abstraction.vue";

const lessons = [
  { id: 1, title: "Inheritance", component: Inheritance },
  {
    id: 2,
    title: "Encapsulation",
    component: Encapsulation,
  },
  {
    id: 3,
    title: "Polymorphism",
    component: Polymorphism,
  },
  {
    id: 4,
    title: "Abstraction",
    component: Abstraction,
  },
];

const selectedLessonId = ref(null);
</script>
<template>
  <div class="lesson-layout">
    <nav class="lesson-sidebar" aria-label="Lessons">
      <h2>Lessons</h2>

      <button
        v-for="lesson in lessons"
        :key="lesson.id"
        type="button"
        :aria-pressed="selectedLessonId === lesson.id"
        @click="selectedLessonId = lesson.id"
      >
        {{ lesson.id }}. {{ lesson.title }}
      </button>
    </nav>

    <main class="lesson-content">
      <div v-if="selectedLessonId === null">
        <h1>The Four Pillars of OOP in C#</h1>
        <p>Choose a lesson to explore a pillar through a C# example.</p>
      </div>

      <component
        v-else
        :is="
          lessons.find((lesson) => lesson.id === selectedLessonId)?.component
        "
        :key="selectedLessonId"
      />
    </main>
  </div>
</template>

<style scoped>
.lesson-layout {
  display: grid;
  grid-template-columns: 220px minmax(0, 1fr);
  gap: 1.5rem;
  align-items: start;
}

.lesson-sidebar {
  display: grid;
  gap: 0.5rem;
  padding: 1rem;
  border: 1px solid #bbded0;
  border-radius: 12px;
}

.lesson-sidebar h2 {
  margin: 0 0 0.25rem;
  font-size: 1rem;
}

.lesson-sidebar button {
  padding: 0.65rem;
  border: 1px solid #bbded0;
  border-radius: 6px;
  background: #f0faf6;
  color: #183c31;
  font: inherit;
  text-align: left;
  cursor: pointer;
}

.lesson-sidebar button[aria-pressed="true"] {
  background: #17634b;
  color: white;
}
</style>
