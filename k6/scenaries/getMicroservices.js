import http from 'k6/http';
import { sleep, group } from 'k6';
import { Trend, Rate, Counter } from 'k6/metrics';
import { check, fail} from 'k6';

export let GetDuration = new Trend('get_duration');
export let GetClientFailRate = new Rate('get_client_fail_rate');
export let GetServerFailRate = new Rate('get_server_fail_rate');
export let GetSuccessRate = new Rate('get_success_rate');
export let GetReqs = new Rate('get_reqs');

// Configuração de carga
export let options = {
    vus: 50,          // Número de usuários virtuais simultâneos
    duration: '60s',  // Duração do teste
    thresholds: {
        req_duration: ['p(95)<1500'], // 95% das requisições devem ter <1500ms
        fail_rate: ['rate<0.05'],     // Máx 5% de falhas
    },
};

export default function () {
    group('Fluxo Produto', () => {
        let res = http.get('https://localhost:7248/api/Produtos');
        let duration = res?.timing?.duration || 0;

        if (!res || res.status === 0) {
            GetServerFailRate.add(1);
            console.error('Request failed or could not connect');
        } else {

            // percentual de resposta e duração
            GetDuration.add(duration || 0);

            // Requests /second
            GetReqs.add(1);

            // Status Request
            GetSuccessRate.add(res.status >= 200 && res.status < 300);
            GetClientFailRate.add(res.status >= 400 && res.status < 500);
            GetServerFailRate.add(res.status >= 500);

            let durationMsg = `Max Duration ${1000/1000}s`;
            if (!check(res, {
                'max duration': (r) => duration < 1000,
            })) {
                fail(durationMsg);
            }
        }

        sleep(1);
    });

    group('Fluxo Pedido', () => {
        let res = http.get('https://localhost:7099/api/Pedidos');
        let duration = res?.timing?.duration || 0;

        if (!res || res.status === 0) {
            GetServerFailRate.add(1);
            console.error('Request failed or could not connect');
        } else {

            // percentual de resposta e duração
            GetDuration.add(duration || 0);

            // Requests /second
            GetReqs.add(1);

            // Status Request
            GetSuccessRate.add(res.status >= 200 && res.status < 300);
            GetClientFailRate.add(res.status >= 400 && res.status < 500);
            GetServerFailRate.add(res.status >= 500);

            let durationMsg = `Max Duration ${1000/1000}s`;
            if (!check(res, {
                'max duration': (r) => duration < 1000,
            })) {
                fail(durationMsg);
            }
        }

        sleep(1);
    });

    group('Fluxo Cliente', () => {
        let res = http.get('https://localhost:7255/api/Clientes');
        let duration = res?.timing?.duration || 0;

        if (!res || res.status === 0) {
            GetServerFailRate.add(1);
            console.error('Request failed or could not connect');
        } else {

            // percentual de resposta e duração
            GetDuration.add(duration || 0);

            // Requests /second
            GetReqs.add(1);

            // Status Request
            GetSuccessRate.add(res.status >= 200 && res.status < 300);
            GetClientFailRate.add(res.status >= 400 && res.status < 500);
            GetServerFailRate.add(res.status >= 500);

            let durationMsg = `Max Duration ${1000/1000}s`;
            if (!check(res, {
                'max duration': (r) => duration < 1000,
            })) {
                fail(durationMsg);
            }
        }

        sleep(1);
    });
    
    group('Fluxo Pagamento', () => {
        let res = http.get('https://localhost:7267/api/Pagamentos');
        let duration = res?.timing?.duration || 0;

        if (!res || res.status === 0) {
            GetServerFailRate.add(1);
            console.error('Request failed or could not connect');
        } else {

            // percentual de resposta e duração
            GetDuration.add(duration || 0);

            // Requests /second
            GetReqs.add(1);

            // Status Request
            GetSuccessRate.add(res.status >= 200 && res.status < 300);
            GetClientFailRate.add(res.status >= 400 && res.status < 500);
            GetServerFailRate.add(res.status >= 500);

            let durationMsg = `Max Duration ${1000/1000}s`;
            if (!check(res, {
                'max duration': (r) => duration < 1000,
            })) {
                fail(durationMsg);
            }
        }

        sleep(1);
    });
}