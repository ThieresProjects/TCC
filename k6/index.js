import getMonolitico from './scenaries/getMolotico.js'
import getMicroservices from './scenaries/getMicroservices.js'
import getEvent from './scenaries/getEvent.js'
import postMonolitico from './scenaries/postMolotico.js'
import postMicroservices from './scenaries/postMicroservices.js'
import postEvent from './scenaries/postEvent.js'
import { group, sleep } from 'k6';

export default () => {
    group('End Point Projeto Monolito - Controler Produto', () => {
        // getMonolitico();
        getMicroservices();
        // getEvent();

        // postMonolitico();
        // postMicroservices();
        // postEvent();
    });

    sleep(1);
}