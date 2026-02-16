import { Room, Client } from "colyseus";
import { Schema, type, MapSchema } from "@colyseus/schema";

export class Player extends Schema {
    @type("number") x = Math.floor(Math.random() * 8);
    @type("number") y = Math.floor(Math.random() * 5);
    @type("boolean") playerColor = false;
}

export class State extends Schema {
    @type({ map: Player }) players = new MapSchema<Player>();

    untyped_attribute = "This attribute won't be sent to the client-side";

    movePlayer(sessionId: string, data: any) {
        const player = this.players.get(sessionId);

        player.x = data.x;
        player.y = data.y;
    }

    playerColor(sessionId: string, data: any) {
        const player = this.players.get(sessionId);

        player.playerColor = data.playerColor;
    }
}

export class StateHandlerRoom extends Room {
    maxClients = 4;
    state = new State();

    onCreate(options) {
        console.log("StateHandlerRoom created!", options);

        this.onMessage("move", (client, data) => {
            this.state.movePlayer(client.sessionId, data);
        });

        this.onMessage("playerColor", (client, data) => {
            this.state.playerColor(client.sessionId, data);
        });
    }

    onJoin(client: Client) {
        console.log(client.sessionId, "joined!");
        this.state.players.set(client.sessionId, new Player());
    }

    onLeave(client) {
        console.log(client.sessionId, "left!");
        this.state.players.delete(client.sessionId);
    }

    onDispose() {
        console.log("Dispose StateHandlerRoom");
    }
}
