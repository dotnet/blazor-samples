export function preventPlusDefault(input) {
  input.addEventListener("keydown", event => {
    if (event.key === "+") {
      event.preventDefault();
    }
  });
}
