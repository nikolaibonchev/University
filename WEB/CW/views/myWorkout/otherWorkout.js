import { html, render } from 'https://unpkg.com/lit-html?module';

const workoutOtherTemplate = () => html `
<section aria-label="Other Workouts">
      <h1 class="section-title">Other Workouts</h1>
    </section>
`;

export function otherWorkoutView () {
  const root = document.querySelector('main');
  render(workoutOtherTemplate(), root);
}