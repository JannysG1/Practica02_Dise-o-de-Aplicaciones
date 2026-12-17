## Preguntas de cierre

1. ¿Qué componente administra la variable energia? ¿Por qué el hijo no la modifica directamente?
La variable energia se administra por el padre, el componente hijo no la modifica directamente ya que podriamos considerar a blazor con un flujo unidireccional  osea unicamente va del padre al hijo mediante el parametro, el hijo recibe mientas que el padre solo es notificado.

2. ¿Por qué en el padre se escribe AlJugar="RestarEnergia" y no AlJugar="RestarEnergia()"?
Pasamos de la referencia al metodo, en si lo que quiere decir que solo estamos invocando el metodo.

3. ¿Qué tipo de dato viaja del hijo al padre en este ejercicio? ¿Dónde se declara ese tipo?
Es un dato de tipo entero o int que representa a la energia, este mismo lo declaramos en el componente del hijo.

4. Si quisieras que el botón Jugar restara 2 de energía en lugar de 1, ¿qué cambiarías y en qué archivo?
Se podria en el metodo notificarjuego(), cambiando el argumento que envia en la invacación del callback de await AlJugar.IvokeAsync(1) a await AlJugar.IvokeAsync(2)
