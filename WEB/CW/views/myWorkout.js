import { html, render } from 'https://unpkg.com/lit-html?module';

const myWorkoutTemplate = () => html `
<section aria-label="Today's workout">
  <h1 class="section-title">Today's workout: workoutName</h1>

  <div class="card-grid card-grid--row">
    <article class="card card--pill">
      <h2 class="card-header">Pull-ups</h2>
    </article>

    <article class="card card--pill">
      <h2 class="card-header">Push-ups</h2>
    </article>

    <article class="card card--pill">
      <h2 class="card-header">Dips</h2>
    </article>

    <article class="card card--pill">
      <h2 class="card-header">Dead Hang</h2>
    </article>
  </div>
</section>
`;

export default function myWorkoutView () {
    const root = document.querySelector('main');
    render(myWorkoutTemplate(), root);
}