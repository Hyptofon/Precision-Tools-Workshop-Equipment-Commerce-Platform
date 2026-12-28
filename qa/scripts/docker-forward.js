const net = require('node:net');

const targetHost = process.env.FORWARD_TARGET_HOST || 'host.docker.internal';
const ports = (process.env.FORWARD_PORTS || '13000,18080,5432,6379,8025')
  .split(',')
  .map((p) => Number(p.trim()))
  .filter((p) => Number.isInteger(p) && p > 0);

for (const port of ports) {
  const server = net.createServer((client) => {
    const upstream = net.connect(port, targetHost);
    client.pipe(upstream);
    upstream.pipe(client);
    const closeBoth = () => {
      client.destroy();
      upstream.destroy();
    };
    client.on('error', closeBoth);
    upstream.on('error', closeBoth);
  });
  server.listen(port, '127.0.0.1');
}
