import { html, render } from 'https://unpkg.com/lit-html?module';

const navigationTemplate = () => html `
  <section class="navigation" aria-label="Primary Navigation">
    <div class="nav-list">

      <a class="nav-item" href="/progression" tabindex="0">
        <div class="nav-icon">
          <img src="assets/icons/progression.svg"/>
        </div>
        <p class="nav-label">progression</p>
      </a>

      <a class="nav-item" href="/myworkout/workout" tabindex="0">
        <div class="nav-icon">
            <img src="assets/icons/myWorkout.svg"/>
        </div>
        <p class="nav-label">myWorkout</p>
      </a>

      <a class="nav-item" href="/settings" tabindex="0">
        <div class="nav-icon">
          <img src="assets/icons/settings.svg"/>
        </div>
        <p class="nav-label">settings</p>
      </a>

    </div>
  </section>
`;

const workoutSubNavTemplate = () => html `
  <section class="navigation navigation--sub">
      <div class="nav-list">

        <a class="nav-item" href="/myworkout/workout">
          <p class="nav-label">workout</p>
        </a>

        <a class="nav-item" href="/myworkout/edit">
          <p class="nav-label">edit</p>
        </a>

        <a class="nav-item" href="/myworkout/other">
          <p class="nav-label">other</p>
        </a>

      </div>
  </section>
`;

export function initNavigation (){
  const root = document.querySelector('#main-nav');
  render(navigationTemplate(), root);
}

export function subNavigation (sub = false){
  const root = document.querySelector('#sub-nav');
  
  if (sub) {
    render(workoutSubNavTemplate(), root);
  } else {
    render(html``, root);
  }
}
