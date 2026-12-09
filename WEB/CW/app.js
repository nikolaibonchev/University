import page from "//unpkg.com/page/page.mjs";
import {initNavigation, subNavigation} from "./partials/navigation.js";
import progressionView from "./views/progression.js";
import {myWorkoutView} from "./views/myWorkout/workout.js";
import {editWorkoutView} from "./views/myWorkout/editWorkout.js";
import {otherWorkoutView} from "./views/myWorkout/otherWorkout.js";
import page404View from "./views/404.js";
import {data, getToday} from '../utility/data.js';

initNavigation();

page('/', () => page.redirect('/progression'));
page('/progression', () => {subNavigation(false); progressionView(data);});
page('/myworkout/workout', () => {subNavigation(true); myWorkoutView(getToday(data));});
page('/myworkout/edit', () => {subNavigation(true); editWorkoutView(data);});
page('/myworkout/other', () => {subNavigation(true); otherWorkoutView();});
page('*', page404View);
page.start();