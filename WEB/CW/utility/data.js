export let data = {
  days: {
    monday: {
      exercises: {
        ex_1: {
          completed: true,
          name: "Push-ups",
          sets: {
            set_1: { actualReps: 16, targetReps: 15 },
            set_2: { actualReps: 15, targetReps: 15 },
            set_3: { actualReps: 15, targetReps: 15 },
          },
          moreCount: 1
        },
        ex_2: {
          completed: true,
          name: "Parallel Bar Dips",
          sets: {
            set_1: { actualReps: 12, targetReps: 10 },
            set_2: { actualReps: 12, targetReps: 10 },
            set_3: { actualReps: 12, targetReps: 10 },
          },
          moreCount: 6
        },
        ex_3: {
          completed: true,
          name: "Pike Push-ups",
          sets: {
            set_1: { actualReps: 10, targetReps: 10 },
            set_2: { actualReps: 10, targetReps: 10 },
            set_3: { actualReps: 8, targetReps: 10 },
          },
          moreCount: 0
        }
      },
      isDayCompleted: true,
      workoutName: "Push"
    },
    tuesday: {
      exercises: {
        ex_1: {
          completed: true,
          name: "Pull-ups",
          sets: {
            set_1: { actualReps: 9, targetReps: 8 },
            set_2: { actualReps: 7, targetReps: 7 },
            set_3: { actualReps: 6, targetReps: 6 },
          },
          moreCount: 1
        },
        ex_2: {
          completed: true,
          name: "Australian Pull-ups",
          sets: {
            set_1: { actualReps: 12, targetReps: 12 },
            set_2: { actualReps: 12, targetReps: 12 },
            set_3: { actualReps: 12, targetReps: 12 },
          },
          moreCount: 0
        },
        ex_3: {
          completed: true,
          name: "Chin-ups",
          sets: {
            set_1: { actualReps: 8, targetReps: 8 },
            set_2: { actualReps: 7, targetReps: 7 },
            set_3: { actualReps: 5, targetReps: 5 },
          },
          moreCount: 0
        }
      },
      isDayCompleted: true,
      workoutName: "Pull"
    },
    thursday: {
      exercises: {
        ex_1: {
          completed: true,
          name: "Bulgarian Split Squats (per leg)",
          sets: {
            set_1: { actualReps: 12, targetReps: 12 },
            set_2: { actualReps: 12, targetReps: 12 },
            set_3: { actualReps: 12, targetReps: 12 },
          },
          moreCount: 0
        },
        ex_2: {
          completed: false,
          name: "Jump Squats",
          sets: {
            set_1: { actualReps: 0, targetReps: 15 },
            set_2: { actualReps: 0, targetReps: 15 },
            set_3: { actualReps: 0, targetReps: 15 },
          },
          moreCount: 0
        },
        ex_3: {
          completed: false,
          name: "Calf Raises",
          sets: {
            set_1: { actualReps: 0, targetReps: 15 },
            set_2: { actualReps: 0, targetReps: 15 },
            set_3: { actualReps: 0, targetReps: 15 },
          },
          moreCount: 0
        },
      },
      isDayCompleted: false,
      workoutName: "Legs"
    },
    friday: {
      exercises: {
        ex_1: {
          completed: false,
          name: "Diamond Push-ups",
          sets: {
            set_1: { actualReps: 0, targetReps: 12 },
            set_2: { actualReps: 0, targetReps: 12 },
            set_3: { actualReps: 0, targetReps: 12 },
          },
          moreCount: 0
        },
        ex_2: {
          completed: false,
          name: "Neutral Grip Pull-ups",
          sets: {
            set_1: { actualReps: 0, targetReps: 8 },
            set_2: { actualReps: 0, targetReps: 8 },
            set_3: { actualReps: 0, targetReps: 8 },
          },
          moreCount: 0
        },
        ex_3: {
          completed: false,
          name: "Bench Dips",
          sets: {
            set_1: { actualReps: 0, targetReps: 15 },
            set_2: { actualReps: 0, targetReps: 15 },
            set_3: { actualReps: 0, targetReps: 15 },
          },
          moreCount: 0
        }
      },
      isDayCompleted: false,
      workoutName: "Upper Body"
    },
    saturday: {
      exercises: {
        ex_1: {
          completed: false,
          name: "Hanging Leg Raises",
          sets: {
            set_1: { actualReps: 0, targetReps: 10 },
            set_2: { actualReps: 0, targetReps: 10 },
            set_3: { actualReps: 0, targetReps: 10 },
          },
          moreCount: 0
        },
        ex_2: {
          completed: false,
          name: "V-ups",
          sets: {
            set_1: { actualReps: 0, targetReps: 15 },
            set_2: { actualReps: 0, targetReps: 15 },
            set_3: { actualReps: 0, targetReps: 15 },
          },
          moreCount: 0
        },
        ex_3: {
          completed: false,
          name: "Superman Back Extensions",
          sets: {
            set_1: { actualReps: 0, targetReps: 15 },
            set_2: { actualReps: 0, targetReps: 15 },
            set_3: { actualReps: 0, targetReps: 15 },
          },
          moreCount: 0
        }
      },
      isDayCompleted: false,
      workoutName: "Core"
    }
  },
  summary: {
    targetTrainingDays: 5,
    trainedDaysCount: 2
  },
  week: 49
};

export let exercisesList = {
  id1: {
    name: "Push-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id2: {
    name: "Parallel Bar Dips",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id3: {
    name: "Pike Push-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id4: {
    name: "Pull-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id5: {
    name: "Australian Pull-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id6: {
    name: "Chin-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id7: {
    name: "Bulgarian Split Squats (per leg)",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id8: {
    name: "Jump Squats",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id9: {
    name: "Calf Raises",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id10: {
    name: "Diamond Push-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id11: {
    name: "Neutral Grip Pull-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id12: {
    name: "Bench Dips",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id13: {
    name: "Hanging Leg Raises",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id14: {
    name: "V-ups",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
  id15: {
    name: "Superman Back Extensions",
    sets: {
      set_1: { actualReps: 0, targetReps: 0 },
      set_2: { actualReps: 0, targetReps: 0 },
      set_3: { actualReps: 0, targetReps: 0 },
    }
  },
};

export function getToday(data){
  for (let [key, day] of Object.entries(data.days)){
    if(!day.isDayCompleted){
      localStorage.setItem("day", key);
      return day;
    }
  }
}

export function updateExercise(values, name){
  let today = localStorage.getItem("day");
  let isCompleted = true;
  let n = 0;
  const exercises = data.days[today].exercises;
  let moreCount = 0;
  for (let ex in exercises){
    if(exercises[ex].name == name){
      for(let i = 1; i < 4; i++){
        let set = exercises[ex].sets[`set_${i}`];
        set.actualReps = values[n];
        moreCount += set.actualReps - set.targetReps;
        if(values[n] <= 0) isCompleted = false;
        n++;
      }
      exercises[ex].completed = isCompleted;
      exercises[ex].moreCount = moreCount;
    }
  }
  updateDay();
}

function updateDay (){
  let today = localStorage.getItem("day");
  const exercises = data.days[today].exercises;
  let exAmount = Object.keys(exercises).length;
  let numCompleted = 0;
  for(let ex in exercises){
    if(exercises[ex].completed == true) numCompleted++;
  }
  
  numCompleted == exAmount? (data.days[today].isDayCompleted = true) : data.days[today].isDayCompleted = false;
}

export function addExercise(ex, day) {
  let exAmount = Object.keys(data.days[day].exercises).length;

  data.days[day].exercises[`ex_${++exAmount}`] = {
    ...ex,
    completed: false,
    moreCount: 0
  };
}